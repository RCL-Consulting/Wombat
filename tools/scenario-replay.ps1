# scenario-replay.ps1 — run the scenario runbook against its own database, beside the dev app.
#
# Usage:
#   tools\scenario-replay.ps1 create <db>                 Create an empty database (the name must start wombat_scenario).
#   tools\scenario-replay.ps1 publish                     Publish Wombat.Web (Debug) to .scenario-app/bin, away from the
#                                                         dev app's locked bin/x64/Release.
#   tools\scenario-replay.ps1 start <db> [port] [smtp=keep] [env=<Name>]
#                                                         Start the published app in Development against <db> on
#                                                         http://localhost:<port> (default 5180), with Wombat:BaseUrl and
#                                                         Wombat:MsfRespondUrl set to that address so emailed links point at
#                                                         it. The options after <db> come in any order. appsettings.Development
#                                                         sends mail to localhost:25; by default this overrides Email:SmtpHost
#                                                         to empty, so every email body is written to the log,
#                                                         .scenario-app/<db>.log, as a "Stub email" line. Pass smtp=keep to
#                                                         use the Development SMTP settings instead.
#                                                         env=<Name> (env=Staging, say) starts it in that environment instead,
#                                                         where the app's own error page answers a failed page load (/Error,
#                                                         states.md) rather than the developer exception page. Outside
#                                                         Development the app reads no user secrets, so each one (the
#                                                         connection string, Wombat:PseudonymSalt) is passed to it as an
#                                                         environment variable, never printed. Nor does it read
#                                                         appsettings.Development: there is no SMTP host, so mail goes to the
#                                                         log whatever smtp says, and no dev accounts are seeded.
#   tools\scenario-replay.ps1 stop [port]                 Stop the app on <port> (default 5180): the Wombat.Web this script
#                                                         started for it, found by its command line, else whatever listens
#                                                         on the port by Get-NetTCPConnection, else by netstat -ano (T391).
#   tools\scenario-replay.ps1 sql <db> "<query>"          Run a query and print the rows (unaligned, | separated).
#   tools\scenario-replay.ps1 sql <db> <file.sql>         The same, reading the query from a file (use this from bash,
#                                                         which strips the double quotes of "TableName" identifiers).
#   tools\scenario-replay.ps1 dump <db> <name>            pg_dump <db> to recovery/<name>.dump.
#   tools\scenario-replay.ps1 restore <dump-name> <db>    Create <db> from recovery/<dump-name>.dump.
#   tools\scenario-replay.ps1 age <db> <days> [ids]       Age activities by <days> days, as if nobody had touched them since:
#                                                         each one's UpdatedOn and every one of its history rows' OccurredOn
#                                                         move back together, so the inbox's "since …" and the status card's
#                                                         "asked you on …" still agree (T350, E5). [ids] is a comma-separated
#                                                         list of activity ids ("21,10"); without it, the two requests Step
#                                                         3.30 ages: Dr Mahlangu's Mini-CEX while it is Requested, and Dr du
#                                                         Plessis's portfolio review. One statement, so all or nothing. It
#                                                         refuses an id that does not exist and a selection that finds
#                                                         nothing, and prints every activity it moved (T337).
#
# The runbook is execution/knowledge/scenario-paediatrics/README.md. The server, user and password come from Wombat.Web's
# user secrets, as tools\db-snapshot.ps1 reads them; nothing here prints the password.

param(
    [Parameter(Mandatory=$true, Position=0)]
    [ValidateSet('create','publish','start','stop','sql','dump','restore','age')]
    [string]$Command,

    [Parameter(Position=1)]
    [string]$Arg1,

    [Parameter(Position=2)]
    [string]$Arg2,

    [Parameter(Position=3)]
    [string]$Arg3,

    [Parameter(Position=4)]
    [string]$Arg4
)

$ErrorActionPreference = 'Stop'

$root = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$appDir = Join-Path $root ".scenario-app"
$recoveryDir = Join-Path $root "recovery"
$webProject = Join-Path $root "src/Wombat.Web/Wombat.Web.csproj"

$pgBin = "C:\Program Files\PostgreSQL\16\bin"
$psql = Join-Path $pgBin "psql.exe"
$pgDump = Join-Path $pgBin "pg_dump.exe"
$pgRestore = Join-Path $pgBin "pg_restore.exe"

function Get-UserSecrets {
    # Every "Key = Value" line `dotnet user-secrets list` prints, in order. Never printed by this script.
    $secrets = [ordered]@{}
    foreach ($line in (& dotnet user-secrets list --project $webProject)) {
        if ($line -match '^\s*([^=]+?)\s*=\s*(.*)$') { $secrets[$matches[1]] = $matches[2].Trim() }
    }
    return $secrets
}

function Get-Connection {
    $secrets = Get-UserSecrets
    if (-not $secrets.Contains('ConnectionStrings:DefaultConnection')) {
        throw "ConnectionStrings:DefaultConnection not found in Wombat.Web user-secrets"
    }
    $conn = $secrets['ConnectionStrings:DefaultConnection']
    $parts = [ordered]@{}
    foreach ($pair in $conn -split ';') {
        if ($pair -match '^\s*([^=]+)\s*=\s*(.+)\s*$') { $parts[$matches[1].Trim()] = $matches[2].Trim() }
    }
    return $parts
}

function Assert-ScenarioName($db) {
    if (-not $db -or $db -notmatch '^wombat_scenario[a-z0-9_]*$') {
        throw "A replay database's name must start wombat_scenario (lower case, digits, underscores): '$db'"
    }
}

function Invoke-Psql($parts, $database, $sql) {
    $env:PGPASSWORD = $parts['Password']
    # Through a file, never -c: Windows PowerShell 5.1 strips the double quotes inside a native argument, which turns
    # "AspNetUsers" into aspnetusers.
    $file = [System.IO.Path]::GetTempFileName()
    try {
        [System.IO.File]::WriteAllText($file, $sql, (New-Object System.Text.UTF8Encoding($false)))
        $output = & $psql -h $parts['Host'] -p $parts['Port'] -U $parts['Username'] -d $database -v ON_ERROR_STOP=1 -t -A -F '|' -f $file 2>&1
    } finally {
        Remove-Item $file -ErrorAction SilentlyContinue
    }
    if ($LASTEXITCODE -ne 0) { throw "psql failed against ${database}: $output" }
    return $output
}

function Get-ConnectionString($parts, $database) {
    $copy = [ordered]@{}
    foreach ($key in $parts.Keys) { $copy[$key] = $parts[$key] }
    $copy['Database'] = $database
    return ($copy.GetEnumerator() | ForEach-Object { "$($_.Key)=$($_.Value)" }) -join ';'
}

switch ($Command) {
    'create' {
        Assert-ScenarioName $Arg1
        $parts = Get-Connection
        $exists = Invoke-Psql $parts 'postgres' "SELECT 1 FROM pg_database WHERE datname = '$Arg1';"
        if ($exists -eq '1') { throw "Database '$Arg1' already exists. Choose another name; this script never drops one." }
        Invoke-Psql $parts 'postgres' "CREATE DATABASE $Arg1 OWNER $($parts['Username']);" | Out-Null
        Write-Host "Created empty database $Arg1. The app's start-up migrates and seeds it."
    }
    'publish' {
        $out = Join-Path $appDir "bin"
        & dotnet publish $webProject -c Debug -o $out
        if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed (exit $LASTEXITCODE)" }
        Write-Host "Published to $out"
    }
    'start' {
        Assert-ScenarioName $Arg1
        $port = '5180'
        $smtpKeep = $false
        $environment = 'Development'
        foreach ($option in @($Arg2, $Arg3, $Arg4) | Where-Object { $_ }) {
            if ($option -match '^\d+$') { $port = $option }
            elseif ($option -eq 'smtp=keep') { $smtpKeep = $true }
            elseif ($option -match '^env=([A-Za-z][A-Za-z0-9]*)$') { $environment = $matches[1] }
            else { throw "Unknown start option '$option': expected a port, smtp=keep or env=<Name>" }
        }
        $development = $environment -eq 'Development'
        $dll = Join-Path $appDir "bin/Wombat.Web.dll"
        if (-not (Test-Path $dll)) { throw "Not published yet: run tools\scenario-replay.ps1 publish" }
        $parts = Get-Connection
        $log = Join-Path $appDir "$Arg1.log"
        # A restart must not truncate the log a replay read its mail from: keep the old one beside it.
        if (Test-Path $log) { Move-Item $log (Join-Path $appDir ("$Arg1-" + (Get-Date -Format 'yyyyMMdd-HHmmss') + ".log")) }
        if (Test-Path "$log.err") { Remove-Item "$log.err" }
        $env:ASPNETCORE_ENVIRONMENT = $environment
        # Outside Development the app reads no user secrets, so each one goes in as an environment variable
        # ("Wombat:PseudonymSalt" as Wombat__PseudonymSalt), as the server's systemd unit passes them. In Development
        # the secrets are read as usual, and only the connection string is passed, naming <db>.
        $passed = @()
        if (-not $development) {
            $secrets = Get-UserSecrets
            foreach ($key in $secrets.Keys) {
                if ($key -eq 'ConnectionStrings:DefaultConnection') { continue }
                $name = $key -replace ':', '__'
                Set-Item -Path "Env:$name" -Value $secrets[$key]
                $passed += $name
            }
        }
        $env:ConnectionStrings__DefaultConnection = Get-ConnectionString $parts $Arg1
        $env:ASPNETCORE_URLS = "http://localhost:$port"
        # Command-line configuration outranks appsettings and user secrets. BaseUrl builds every emailed link.
        # MsfRespondUrl must sit on BaseUrl's scheme, host and port, or Open campaign is refused.
        $appArgs = @("`"$dll`"", "--Wombat:BaseUrl=http://localhost:$port", "--Wombat:MsfRespondUrl=http://localhost:$port/msf/respond")
        if (-not $smtpKeep) { $appArgs += "--Email:SmtpHost=" }
        try {
            $process = Start-Process -FilePath 'dotnet' -ArgumentList $appArgs -WorkingDirectory (Join-Path $appDir "bin") `
                -RedirectStandardOutput $log -RedirectStandardError "$log.err" -PassThru -WindowStyle Hidden
        } finally {
            Remove-Item Env:ConnectionStrings__DefaultConnection
            foreach ($name in $passed) { Remove-Item "Env:$name" }
            Remove-Item Env:ASPNETCORE_ENVIRONMENT
        }
        $mail = if ($smtpKeep -and $development) { 'Development SMTP settings' } else { 'the log' }
        Write-Host "Started pid $($process.Id) on http://localhost:$port in $environment against $Arg1; mail to $mail; log $log"
        if (-not $development) {
            Write-Host "User secrets passed as environment variables: the connection string and $($passed.Count) more. No dev accounts are seeded."
        }
    }
    'stop' {
        if ($Arg1 -and $Arg1 -notmatch '^\d+$') { throw "A port is a whole number: tools\scenario-replay.ps1 stop [port]" }
        $port = if ($Arg1) { [int]$Arg1 } else { 5180 }
        # Get-NetTCPConnection alone missed a replay app that answered on its port (T391), so three lookups, in order:
        #   1. the app this script started: a dotnet process whose command line names Wombat.Web.dll and
        #      --Wombat:BaseUrl=http://localhost:<port> (the port followed by a space, a quote or the end, so 5180 is
        #      never 51800);
        #   2. Get-NetTCPConnection's listener on the port, IPv4 or IPv6;
        #   3. netstat -ano's LISTENING line for the port, which reads the same table another way.
        # The first that finds anything decides, and only what it found is stopped.
        $how = $null
        $pids = @()
        $pattern = '(?i)Wombat\.Web\.dll.*--Wombat:BaseUrl=http://localhost:' + $port + '(?=[\s"/]|$)'
        $apps = @(Get-CimInstance Win32_Process -Filter "Name = 'dotnet.exe'" -ErrorAction SilentlyContinue |
            Where-Object { $_.CommandLine -and $_.CommandLine -match $pattern })
        if ($apps.Count -gt 0) { $pids = @($apps | ForEach-Object { [int]$_.ProcessId }); $how = 'its command line' }
        if ($pids.Count -eq 0) {
            $pids = @(Get-NetTCPConnection -LocalPort $port -State Listen -ErrorAction SilentlyContinue |
                ForEach-Object { [int]$_.OwningProcess } | Where-Object { $_ -gt 0 })
            if ($pids.Count -gt 0) { $how = 'Get-NetTCPConnection' }
        }
        if ($pids.Count -eq 0) {
            $line = '^\s*TCP\s+\S+:' + $port + '\s+\S+\s+LISTENING\s+(\d+)\s*$'
            $pids = @(@(& netstat -ano -p TCP 2>$null) + @(& netstat -ano -p TCPv6 2>$null) |
                ForEach-Object { if ($_ -match $line) { [int]$matches[1] } } | Where-Object { $_ -gt 0 })
            if ($pids.Count -gt 0) { $how = 'netstat' }
        }
        $pids = @($pids | Sort-Object -Unique)
        if ($pids.Count -eq 0) { Write-Host "Nothing listens on $port, and no Wombat.Web started for it runs."; break }
        foreach ($id in $pids) {
            Stop-Process -Id $id -Force -ErrorAction SilentlyContinue
            Wait-Process -Id $id -Timeout 10 -ErrorAction SilentlyContinue
            if (Get-Process -Id $id -ErrorAction SilentlyContinue) { throw "pid $id on $port did not stop." }
        }
        Write-Host "Stopped pid $($pids -join ', ') on $port (found by $how)."
    }
    'sql' {
        Assert-ScenarioName $Arg1
        if (-not $Arg2) { throw "Query required: tools\scenario-replay.ps1 sql <db> `"<query>`" (or a path to a .sql file)" }
        # A .sql file sidesteps the shells: called from bash, the double quotes around "TableName" identifiers are lost.
        $query = if ($Arg2 -like '*.sql' -and (Test-Path $Arg2)) { Get-Content -Raw $Arg2 } else { $Arg2 }
        $parts = Get-Connection
        Invoke-Psql $parts $Arg1 $query
    }
    'dump' {
        Assert-ScenarioName $Arg1
        if (-not $Arg2) { throw "Name required: tools\scenario-replay.ps1 dump <db> <name>" }
        $parts = Get-Connection
        if (-not (Test-Path $recoveryDir)) { New-Item -ItemType Directory -Path $recoveryDir | Out-Null }
        $path = Join-Path $recoveryDir "$Arg2.dump"
        $env:PGPASSWORD = $parts['Password']
        & $pgDump -h $parts['Host'] -p $parts['Port'] -U $parts['Username'] -d $Arg1 -Fc -f $path
        if ($LASTEXITCODE -ne 0) { throw "pg_dump failed (exit $LASTEXITCODE)" }
        Write-Host "Wrote $path ($([math]::Round((Get-Item $path).Length / 1MB, 2)) MB)"
    }
    'restore' {
        if (-not $Arg1) { throw "Dump name required: tools\scenario-replay.ps1 restore <dump-name> <db>" }
        Assert-ScenarioName $Arg2
        $path = Join-Path $recoveryDir "$Arg1.dump"
        if (-not (Test-Path $path)) { throw "No dump at $path" }
        $parts = Get-Connection
        $exists = Invoke-Psql $parts 'postgres' "SELECT 1 FROM pg_database WHERE datname = '$Arg2';"
        if ($exists -eq '1') { throw "Database '$Arg2' already exists. Choose another name; this script never drops one." }
        Invoke-Psql $parts 'postgres' "CREATE DATABASE $Arg2 OWNER $($parts['Username']);" | Out-Null
        $env:PGPASSWORD = $parts['Password']
        & $pgRestore -h $parts['Host'] -p $parts['Port'] -U $parts['Username'] -d $Arg2 --no-owner --no-acl $path
        if ($LASTEXITCODE -ne 0) { throw "pg_restore failed (exit $LASTEXITCODE)" }
        Write-Host "Restored $path into $Arg2."
    }
    'age' {
        Assert-ScenarioName $Arg1
        if ($Arg2 -notmatch '^\d+$' -or [int]$Arg2 -lt 1 -or [int]$Arg2 -gt 3650) {
            throw "Days required, a whole number from 1 to 3650: tools\scenario-replay.ps1 age <db> <days> [ids]"
        }
        $days = [int]$Arg2
        $parts = Get-Connection
        if ($Arg3) {
            $ids = @($Arg3 -split '[,\s]+' | Where-Object { $_ })
            foreach ($id in $ids) { if ($id -notmatch '^\d+$') { throw "An activity id is a whole number: '$id'" } }
            $idList = ($ids | ForEach-Object { [int]$_ } | Sort-Object -Unique) -join ','
            $found = @(Invoke-Psql $parts $Arg1 "SELECT ""Id"" FROM ""Activities"" WHERE ""Id"" IN ($idList);" | Where-Object { $_ })
            $missing = @($idList -split ',' | Where-Object { $found -notcontains $_ })
            if ($missing.Count -gt 0) { throw "No activity $($missing -join ', ') in ${Arg1}; nothing was aged." }
            $selection = "SELECT ""Id"" FROM ""Activities"" WHERE ""Id"" IN ($idList)"
        } else {
            # Step 3.30's two requests, chosen as its Note once chose them: by type, registrar and (the Mini-CEX) state.
            $selection = @"
SELECT a."Id" FROM "Activities" a
JOIN "ActivityTypes" t ON t."Id" = a."ActivityTypeId"
JOIN "AspNetUsers" u ON u."Id" = a."SubjectUserId"
WHERE (t."Key" = 'mini_cex_cpsa' AND u."Email" = 'mahlangu@kgk.wombat.local' AND a."CurrentState" = 'requested')
   OR (t."Key" = 'portfolio_review_cpsa' AND u."Email" = 'duplessis@kgk.wombat.local')
"@
        }
        # One statement: the activities and their history rows move together or not at all.
        $sql = @"
WITH target AS ($selection),
moved AS (
  UPDATE "Activities" a SET "UpdatedOn" = a."UpdatedOn" - make_interval(days => $days)
  FROM target WHERE a."Id" = target."Id"
  RETURNING a."Id", a."ActivityTypeId", a."SubjectUserId", a."CurrentState", a."UpdatedOn"),
history AS (
  UPDATE "ActivityTransitions" h SET "OccurredOn" = h."OccurredOn" - make_interval(days => $days)
  FROM target WHERE h."ActivityId" = target."Id"
  RETURNING h."ActivityId")
SELECT m."Id", t."Key", u."Email", m."CurrentState", to_char(m."UpdatedOn" AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI:SS'),
  (SELECT count(*) FROM history WHERE history."ActivityId" = m."Id")
FROM moved m
JOIN "ActivityTypes" t ON t."Id" = m."ActivityTypeId"
JOIN "AspNetUsers" u ON u."Id" = m."SubjectUserId"
ORDER BY m."Id";
"@
        $rows = @(Invoke-Psql $parts $Arg1 $sql | Where-Object { $_ })
        if ($rows.Count -eq 0) { throw "The selection found no activity in $Arg1; nothing was aged." }
        $historyRows = ($rows | ForEach-Object { [int](($_ -split '\|')[-1]) } | Measure-Object -Sum).Sum
        Write-Host "Aged $($rows.Count) activities and $historyRows history rows in $Arg1 by $days days:"
        Write-Host "Id|Type|Registrar|State|UpdatedOn now (UTC)|History rows moved"
        $rows | ForEach-Object { Write-Host $_ }
    }
}
