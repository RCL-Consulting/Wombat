# data-export.json, version 5

Generated from `data-export.schema.json` by `DataExportSchemaTests`; do not edit by hand. Regenerate by running
that class with `WOMBAT_WRITE_SCHEMA_REFERENCE=1`.

Everything Wombat holds about one person, as the data-export.json file in the zip a completed Access or Export data-rights request downloads (AccessReportBuilder). Times are UTC (ISO 8601); calendar dates are yyyy-MM-dd. A property whose value is null is left out.

## The file

| Field | Type | Always there | Description |
|---|---|---|---|
| `schemaVersion` | integer, always 5 | yes | This file's version. 2 (T130): a progress entry is one semester's tally. 3 (T405): each recorded document says its kind. 4 (T277): the audit section lists every entry, live and archived, each saying whether it was archived; before, it was the newest 500 live entries. 5 (T139): the person's trainee profiles, with their programme dates and recorded leave. |
| `generatedOn` | string (date-time) | yes | When the download was made (UTC). |
| `profile` | `profile` | no | The person's account. Left out when the account no longer exists. |
| `traineeProfiles` | array of `traineeProfile` | yes | Every programme the person was admitted to as a trainee, running or ended, oldest start first. |
| `activities` | array of `activity` | yes | Every activity the person is the subject or the author of, in any state. |
| `committeeReviews` | array of `committeeReview` | yes | Every committee review of the person. |
| `msfCampaigns` | array of `msfCampaign` | yes | Every feedback campaign about the person. The respondents' answers are not here: they are given to the person only as the released, pooled report. |
| `curriculumProgress` | array of `curriculumProgress` | yes | The person's tally against each curriculum item, one entry per item per semester. |
| `auditEntries` | array of `auditEntry` | yes | Every audit entry of an action the person took, in the live log and in the archive; none is left out. Newest first, entries of one moment by id, highest first. |
| `portfolioExports` | array of `portfolioExport` | yes | Every document Wombat produced about the person and recorded, so it can be verified. |

## `profile`

The person's account.

| Field | Type | Always there | Description |
|---|---|---|---|
| `userId` | string | yes | The person's Wombat user id. |
| `email` | string | no | The account's email address. |
| `userName` | string | no | The account's sign-in name. |
| `firstName` | string | yes | The person's first name. |
| `lastName` | string | yes | The person's last name. |
| `institutionId` | integer | no | The id of the institution the account belongs to. |
| `actingRole` | string | no | The acting role the person last chose (T335). Left out until they first switch. |
| `specialityIds` | array of integer | yes | The ids of the specialities the account is scoped to. |
| `subSpecialityIds` | array of integer | yes | The ids of the sub-specialities the account is scoped to. |

## `traineeProfile`

One programme the person was admitted to (T139).

| Field | Type | Always there | Description |
|---|---|---|---|
| `id` | integer | yes | The trainee profile's id. |
| `institutionId` | integer | yes | The id of the institution the person trains at on this programme. |
| `curriculumId` | integer | yes | The id of the curriculum version the programme follows. |
| `programmeStartDate` | string (date) | yes | The programme's first day. |
| `expectedCompletionDate` | string (date) | yes | The last day of 48 months of training from the start, pushed out by every day of recorded leave: a plan, not an end. |
| `isActive` | boolean | yes | True while the programme runs; false once it has ended. |
| `completedOn` | string (date) | no | The day the programme was completed (graduation). Left out unless it was. |
| `deactivatedOn` | string (date) | no | The last day of a programme ended without completing it (a withdrawal or an erasure). Left out unless it was. |
| `leave` | array of `traineeLeave` | yes | The leave recorded on the programme, earliest first. |

## `traineeLeave`

One recorded interruption of training (T139), which pushed the expected completion out by its days.

| Field | Type | Always there | Description |
|---|---|---|---|
| `fromDate` | string (date) | yes | The first day of leave. |
| `toDate` | string (date) | yes | The last day of leave. |
| `kind` | string: Maternity, LongSick | yes | The kind of leave: Maternity or LongSick (long sick leave). |
| `days` | integer | yes | The days it holds, both ends included. |

## `activity`

One activity: an assessment, a log entry, a reflection or any other form an activity type defines.

| Field | Type | Always there | Description |
|---|---|---|---|
| `id` | integer | yes | The activity's id. |
| `activityTypeId` | integer | yes | The id of the activity's type. |
| `subjectUserId` | string | yes | The user id of the person the activity is about. |
| `createdByUserId` | string | yes | The user id of the person who created it. |
| `currentState` | string | yes | Its workflow state's key, such as draft, submitted or completed. |
| `dataJson` | string | yes | The form's answers, as a JSON document in a string, keyed by the type's field keys. |
| `createdOn` | string (date-time) | yes | When it was created (UTC). |
| `updatedOn` | string (date-time) | yes | When it was last changed (UTC). |

## `committeeReview`

One committee review of the person's progress.

| Field | Type | Always there | Description |
|---|---|---|---|
| `id` | integer | yes | The review's id. |
| `traineeUserId` | string | yes | The user id of the person reviewed. |
| `panelId` | integer | yes | The id of the panel that sat. |
| `state` | string: Scheduled, InProgress, Decided, Ratified, UnderAppeal, Final, Withdrawn | yes | The review's state. |
| `reviewPeriodFrom` | string (date) | yes | The first day of the period reviewed. |
| `reviewPeriodTo` | string (date) | yes | The last day of the period reviewed. |
| `scheduledOn` | string (date) | yes | The day the review sits. |
| `decisionCount` | integer | yes | How many decisions it recorded. |

## `msfCampaign`

One feedback campaign about the person.

| Field | Type | Always there | Description |
|---|---|---|---|
| `id` | integer | yes | The campaign's id. |
| `templateId` | integer | yes | The id of the questionnaire it used. |
| `kind` | string: Msf, LearnerFeedback | yes | Which questionnaire: Msf (multi-source feedback) or LearnerFeedback (T164). |
| `state` | string: Draft, Open, Closed, UnderReview, Released, Withdrawn | yes | The campaign's state. |
| `opensOn` | string (date) | yes | The first day respondents may answer. |
| `closesOn` | string (date) | yes | The last day respondents may answer. |

## `curriculumProgress`

The person's tally against one curriculum item in one semester (T130).

| Field | Type | Always there | Description |
|---|---|---|---|
| `curriculumItemId` | integer | yes | The id of the curriculum item. |
| `academicYear` | integer | yes | The calendar year the semester runs in. |
| `semester` | integer | yes | The semester: 1 or 2. |
| `countsSoFar` | integer | yes | How many activities counted towards the item in the semester. |
| `minimumLevelReachedCount` | integer | yes | How many of those reached the item's minimum entrustment level. |
| `lastObservedOn` | string (date) | no | The day of the latest activity counted. Left out when none was. |
| `lastObservedOnDeclared` | boolean | yes | False when lastObservedOn is only the day a form was created, not a date stated on it (T219). |
| `lastUpdated` | string (date-time) | yes | When the tally last changed (UTC). |

## `auditEntry`

One audit entry of an action the person took.

| Field | Type | Always there | Description |
|---|---|---|---|
| `id` | string (uuid) | yes | The entry's id. |
| `occurredAt` | string (date-time) | yes | When the action happened (UTC). |
| `category` | string: Command, Authentication, Permission, Committee, Msf, Export, DataRights, Job, ActivityType | yes | The kind of action. |
| `action` | string | yes | The action's name, such as Login or CreateActivityCommand. |
| `subjectType` | string | no | The kind of record the action was done to. Left out when none was recorded. |
| `subjectId` | string (uuid) | no | The id of the record the action was done to. Left out when none was recorded. |
| `success` | boolean | yes | Whether the action succeeded. |
| `archived` | boolean | yes | True when the entry has been moved from the live log to the archive, after its retention window (T277). |

## `portfolioExport`

One document Wombat produced about the person and recorded.

| Field | Type | Always there | Description |
|---|---|---|---|
| `id` | integer | yes | The record's id. |
| `exportedOn` | string (date-time) | yes | When the document was produced (UTC). |
| `fileName` | string | yes | The document's file name. |
| `contentHash` | string | yes | The document's SHA-256, in hex, by which /portfolio/verify answers for it. |
| `kind` | string: Portfolio, StarCertificate, DataExportSummary | yes | Which document (T405). |
