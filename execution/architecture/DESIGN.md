# Design system

> **2026-09-27: the structural lock is lifted for the Claude Design restructure (W-008).** The operator chose a
> restructure with UX in scope. The shell, the navigation, the role dashboards, the page shapes and the task flows may
> change, not only the colours (`execution/DECISIONS.md` W-008; `design/BRIEF.md` § 4). So the lock this file states
> no longer binds the redesign. That lock is three passages:
> - the opening's "ported structurally from ClinicAssist … Only the colours differ";
> - § Non-negotiables' "Ask before widening the contract … silently deleting or renaming existing ones is not";
> - § Historical context's "Change the colours in `:root`, keep everything else".
>
> - **Everything below still binds whatever has not been redesigned.** A page that no redesigned flow has reached keeps
>   this contract, its class names and the tests that pin them.
> - **Each redesigned flow amends this file deliberately,** in the same task as its Razor, its `app.css` and the tests
>   that pin what it changes (`design/BRIEF.md` § 9). It then adds itself to the list below, with its date and commit.
> - **The invariants in `design/BRIEF.md` § 4.4 bind every redesign.** For example, every nav link opens a page that
>   admits the role, and there is one `<h1>` per page.
> - **Redesigned so far:** flow 01, the shell (2026-09-27, T335, `b347e11c`); flow 02, sign-in and account (2026-09-28,
>   T339, `f50dffb2`: § Account / auth page); flow 03, a registrar files an activity (2026-09-29, T342, `725237ee`:
>   § Form system "The activity form", § Alerts "An action's outcome on a record page", § Page-level patterns "List
>   page" and "Record page with a workflow", § Dashboard page); flow 04, an assessor works their inbox (2026-09-30,
>   T350, `06aa51d7`: § Form system "The activity form" (R4, the rung picker and the request fold), § Badges (Overdue),
>   § Page-level patterns "List page" (R2, the Activity inbox) and "Record page with a workflow" (R3, the way on, the
>   note panel), § Dashboard page (R1, the Assessor's Home and the other-role line); flow 05, a registrar reads where
>   they stand (2026-10-04, T355, `b020c942`: § Dashboard page (R1, the Trainee's Home), § Page-level patterns
>   "Record page under a personal link" (R2, R5, the EPA page) and "List page" (My activities' Credit link),
>   § Dashboard layout grid "The progress figures" (R3, and My progress), § Badges "Entrustment standing" (R4, the panel
>   and the trajectory), § Table system (the paused mark), and § app.css section order (one Progress section); flow 06,
>   watching the programme (2026-10-05, T358: § The NavMenu (the flat limit without the personal links, the four
>   roles' menus, the owner table's two rows), § Dashboard layout grid (the staff target cards, the programme's figures,
>   the progressbar rule's `aria-hidden` exception, the card title's badge tone), § Page-level patterns "List page" (the
>   filters applied with Show) and "Dashboard page" (the Coordinator's header action, the guard on eager reads, the
>   oversight Homes), and § app.css section order (one Programme section)); flow 07, the review sitting (2026-10-12,
>   T361, D53: § Committee agenda (the agenda is the page, the opened line, the evidence reader), "The sitting bar",
>   § The chair's controls and "The decision" (no deferral: Not decided at this sitting), § Entrustment-only reviews,
>   § Detail page, § Button system (the page-action exception), § Layout grid "Stacking", "Record page with a workflow"
>   (the return link), § Decisions due (Not decided, amber), and § app.css section order (one Review sitting section));
>   flow 08, the committee calendar (2026-10-13, T364: § Decisions due (the Trainee filter and line, one action a row,
>   By EPA in the fold, Scheduled grey), § Pager (the page-size label, the focus on the list's heading), § Form system
>   (the seat picker, Review type as radios, dates in the date input), § Table system (one action a row; Committee
>   reviews), § Page-level patterns "Form page" (Schedule a review at /committee/reviews/new) and "Decision panels and
>   a decision panel's page", the owner table's new row, and § app.css section order (four Committee calendar sections));
>   flow 09, outcomes, STARs and appeals (2026-10-14, T366, with T367: § Badges (an appeal's Open, Dismissed, Remitted),
>   § Button system (a dialog with a field), § Table system (both stack classes, flow 03's note row generalised, the STAR
>   register), § Form system (the reason's counter; options that are sentences as radios), § Page-level patterns (My
>   committee reviews, their review at /committee/my-reviews/{id}, the loading heads), § Detail page and § The chair's
>   controls (Go to the appeal, the resolve form's quorum line and refusal), § Entrustment-only reviews "The trainee's
>   reviews", § Accessibility (the label in the name, the filtered count's status), the owner table's new row, and §
>   app.css section order (three Outcomes, STARs and appeals sections)); flow 10, the MSF campaign (2026-10-15, T369:
>   § The MSF campaign page, New MSF campaign, the campaign list and the MSF report page (the status card, Close and
>   Release in dialogs, no results before close), their MSF reports and their report at /msf/my-reports/{id}, § The
>   programme's MSF coverage, § Anonymous static page (/msf/respond's h1 and Alert per state), § Form system (the
>   required mark on the MSF forms, the narrative's counter without maxlength), § Table system (which MSF tables stack),
>   the dialogs at 390, the owner table's new rows, and § app.css section order (four MSF campaign sections)); flow 11,
>   onboarding (2026-10-20, T373: § The invitations list (the list is the page; Delivery a word with its note row;
>   Expired, not used; Revoke… confirmed) and the OneTimeLink, § Page-level patterns "Invite a person" and "Admit ‹name›"
>   (Trainees' three sections, the result on Trainees), § Dashboard page (the pending registrar's wait card), § Account /
>   auth page (Register's start path and cookie, its cards, its refusals under their fields), § Form system (the required
>   mark, only the chosen role's fields, a value that follows another is an `<output>`), § Table system (`StackWide`),
>   § Button system (every dialog's buttons and the header's actions at 390), the owner table's two rows, and § app.css
>   section order (three Onboarding sections)); flow 12, people admin (2026-10-23, T376: § Button system (a destructive
>   action is an outline trigger), § Form system (a form in a note panel, the assessor training form), § Table system
>   (Users' table), § Page-level patterns (Users, Assessors, the user page, their institution's record, SSO mappings,
>   their Home), the owner table's rows, and § app.css section order (five People admin sections)); flow 13, graduation
>   and exit (2026-10-27, T379: § The NavMenu (Export portfolio for a record holder, My authorisations and My activities
>   under My progress, the staff export's row), § Button system (the programme's two ends as outline triggers), § Table
>   system (Trainees' Completed and closed), § Badges (Completed, Withdrawn), § Page-level patterns (the profile is
>   "‹name›'s programme", the Unavailable pages, Export portfolio own and staff, the record's pages under a personal
>   link, the former trainee's Home card), § Account / auth page (Verify portfolio export), and § app.css section order
>   (four Graduation and exit sections)); flow 14, data rights (2026-10-30, T387: § Button system (an erasure is approved
>   through its dialog, which opens on Cancel), § Table system (`DataTable`'s `Class`, the three data-rights tables, the
>   queue stacks from 1100px), § Form system (the refusal first in `aria-describedby`; the decision note's counter),
>   § Alerts (the erased request's standing notice, the live requester name in every result), § Badges
>   (DataRightsRequest), § Page-level patterns (Unavailable for a null read, the request's crumb, My data rights, Data
>   rights requests and a data rights request), and § app.css section order (three Data rights sections)); flow 15, an institution adopts the catalogue
>   (2026-11-02, T392: § Table system (the own EPA and item marked in words, never a badge, on the admin pages; no list
>   edits a row in place; the items table compact, Window and weight on the item's page), § Form system (adoption by rows,
>   never a picker option; refusals under their field on the EPA, item and profile pages), § Button system (superseding
>   adoption and the move confirmed; Deactivate… and Remove… open dialogs), § Page-level patterns (an EPA titled by the
>   EPA, a national EPA and item a record, Unavailable for an EPA, a curriculum and an item, the Administrator's Show,
>   the EPA pager), the NavMenu table (Curriculum adoptions gone), and § app.css section order (four catalogue sections)).
>   Flow 16, the College keeps the national catalogue (2026-11-05, T394: § Table system (the catalogue's 1024px stack,
>   Curricula and the items at 1150px; one-word columns `.col-fit--wide`), § Button system (Save's question returns the focus to Save), § Alerts (one
>   Unavailable markup, its last crumb the h1; the College's tree, a speciality and a sub-speciality), § Page-level
>   patterns "Detail page" (the College's tree, the College's, a speciality's and a sub-speciality's records with one
>   Status group, a scale's in-use line, its rung refusal and Put back, the reach lines and EV2's, Q19's read-out), the
>   NavMenu table (the specialities one tree; the scales list read-only for the College admin), and § app.css section
>   order (five Flow 16 sections)).
>   Flow 17, build and publish an activity type (2026-11-10, T398: § Table system (the list joins the 1150px stack, its one-word columns
>   `.col-fit--wide`; the 1024px stack takes
>   the builder's "Moves, as saved"; a single action column), § Form system (the builder's refusals at their place,
>   the section key's), § Button system (Publish saves first and asks first; Discard's two bodies; Up/Down at the ends),
>   § Page-level patterns "List page" (Activity types: search with Show and Clear, own rows first, Set by, the release
>   line) and § Builder layout (a tabs pattern, the field editor in place, the read in words, F1's Discard), and § app.css
>   section order (two Flow 17 sections)).
>   Flow 18, the operator keeps the platform running (2026-11-12, T400: § Dashboard page (the Administrator's Home, its
>   System health lines in words, the status dots retired), § Page-level patterns (the institutions' list, create page
>   and record with Deactivate…/Reactivate… dialogs; Scheduled jobs and Run history as pages; the audit log and an
>   entry, its payload region), § Table system (Institutions, Scheduled jobs and the audit log join the 1150px stack, Run
>   history the 1024px one; an error's column asks for a share), § Button system (Run now on a disabled job unavailable;
>   `ConfirmDialog`'s action mode), § Pager (Run history and the audit log), the null-read words (Institution
>   unavailable), and § app.css section order (three Flow 18 sections)).
>   Flow 19, the emails (2026-11-29, T403 with T320: § Email (one shell, `EmailTemplateBase.Render`, an HTML body and
>   its text twin; the palette from app.css's tokens; the move, committee, reminder, digest, expiry and one-off mails;
>   what the build settled beyond the boards), the NavMenu table (My committee reviews for a former trainee), and
>   § Page-level patterns (the reminder dialog's sender and item line as the mail's; Lodge appeal for the Trainee role
>   only)).
>   Flow 20, the PDFs (2026-12-01, T405: § PDF (the portfolio's title page and slim header, the certificate by its
>   five states, the data-export summary; `PdfPalette`, the embedded faces, a heading kept with its first content and a
>   row kept whole, the footer's verify line; what the build departs from the boards) and § Verify (the four answers,
>   a certificate's status now, no name)).
>   Flow 21, the builder's editors (2026-12-02, T420: § Builder layout (Shown and its conditions, Section's Move to,
>   Repeat this section…, the workflow editor's two tables with Fill with and the derived diagram, the credit editor's
>   cards, Edit as JSON as a disclosure, kept-as-written, Copy to a new type and `?from=`, the name rule, the new refusals'
>   places, the wording-only parts), § Form system (a condition a fieldset; Repeat as a form in a note panel; the new
>   prefixes), § Table system (the workflow tables stack from 1150px; an editor row; the refused and open stripes),
>   § Button system (Fill with, the disclosure, three more `aria-disabled` reasons, Copy to a new type and its guard),
>   § Alerts (a warning inside an editor; a copy's notice), § Accessibility (a status line named by the focused heading)
>   and § app.css section order (two Flow 21 sections)).

This file is the visual contract for the Wombat rewrite. It exists because the first pass at T010 said "copy ClinicAssist" without enumerating what that actually means, and the current `Wombat.Web/wwwroot/app.css` is still the 37-line Blazor default — raw `<h1>` + `<table class="table">` — which is nowhere near the reference.

The design system is **ported structurally from ClinicAssist** (same token names, same component class names, same spacing scale, same layout grid) with a **new Wombat palette**. That means `t010` ships the card system, the button system, the form system, the pager, the validation summary, etc. with the same class names ClinicAssist uses, so muscle memory transfers and the Razor pages look identical in shape. Only the colours differ.

Read this once at the start of any task that renders HTML (T010, T011, T019, and any new UI task). When a task says "use `.detail-card`" it means the class defined here.

## Files that own the design system

```
src/Wombat.Web/
├── wwwroot/
│   ├── app.css                                   ← global design system (sections below)
│   ├── fonts/                                    ← the two self-hosted faces, each beside its OFL text (W-011)
│   │   ├── SourceSans3VF-Upright.ttf.woff2       ← body face, Adobe's release 3.052R, unmodified
│   │   ├── SourceSans3VF-Italic.ttf.woff2
│   │   ├── SourceSans3-OFL.txt                   ← Adobe's LICENSE.md at 3.052R, whole
│   │   ├── fraunces-var.woff2                    ← the wordmark's display face (T089)
│   │   └── Fraunces-OFL.txt                      ← the Fraunces project's OFL.txt
│   ├── icons/                                    ← inline-SVG sprite files, one per icon
│   └── lib/…                                     ← bootstrap grid only, if needed; no Bootstrap components
└── Components/
    ├── Layout/
    │   ├── MainLayout.razor                      ← the shell: toggle, one <header> (brand, NavMenu, account row), main (T335)
    │   ├── MainLayout.razor.css                  ← the shell's grid at both widths, the phone bar and menu, the error bar
    │   ├── NavMenu.razor                         ← the role head and switch, the acting role's links, the personal links
    │   ├── NavMenu.razor.css                     ← the panel, the role head, the scrolling list, the group headings
    │   ├── NavItemLink.razor                     ← one nav row; lit (class active, aria-current) as NavOwners says
    │   └── NavItemLink.razor.css                 ← the row: 28px, 44px on a phone; hover, current, the nav ring
    └── Shared/
        ├── Icon.razor                            ← <Icon Name="check" /> renders inline SVG
        ├── PageHeader.razor                      ← trail + <h1> (an Icon before it, optional) + subtitle + action slot; renders ActingRoleSwitchAlert
        ├── ActingRoleSwitchAlert.razor           ← "You are now acting as …" once, after a switch (§ Acting role, T335)
        ├── Breadcrumbs.razor                     ← the trail PageHeader draws (§ Page-level patterns, T335)
        ├── DataTable.razor                       ← generic list shell using .clinic-table
        ├── FormField.razor                       ← <label> + input slot + validation message
        ├── PasswordField.razor                   ← label + password input + Show toggle; wombat.js drives it static (T339)
        ├── PasswordRules.razor                   ← "The new password needs:" and the six rules, under a new password (T339)
        ├── Alert.razor                           ← one message by kind; extra attributes (tabindex, autofocus) pass through
        ├── ConfirmDialog.razor                   ← modal confirm: @onclick action mode, or form mode, a posted <form> (T339)
        ├── ActionResult.razor                    ← .action-result region; takes the focus when an action is done (T234)
        ├── InFlight.cs                           ← aria-disabled for a button whose own action runs (T234 review)
        ├── EpaLabel.razor                        ← "Code — Title", "(no longer in use)" muted beside it when not in force (T255)
        ├── PagerControls.razor                   ← .pager .pager-actions .pager-page-size
        ├── StatePanel.razor                      ← empty / loading / error state shells; OnRetry adds Try again (T339)
        ├── DashboardCard.razor                   ← <DashboardCard Title=…> wraps .detail-card; its title an <h2>, IsLoading, Count
        ├── DashboardFrame.razor                  ← a dashboard's grid, busy while it reads; one alert + Try again if it fails (T335)
        ├── RoleDashboard.cs                      ← base of a dashboard that reads one summary: the read, the retry, the log (T335)
        ├── ReferenceBlock.razor                  ← "Reference" + the trace id + the time in SAST, on the error page (T335)
        ├── Skeleton.razor                        ← <div class="skeleton" />
        └── WholeDates.razor                      ← text whose ISO dates never break at a hyphen: each a .nowrap span (T385)
```

`app.css` is the one global stylesheet. Component-scoped `.razor.css` files exist where a component has styles that do not belong in `app.css` (`MainLayout.razor.css`, `NavMenu.razor.css`, `NavItemLink.razor.css`, `ReconnectModal.razor.css`).

**The navigation is written in C#, not in Razor** (2026-09-27, T335, flow 01). `src/Wombat.Web/Navigation/NavItems.cs`
declares every nav item and which the acting role is offered (§ The NavMenu); `Navigation/NavOwners.cs` is the owner
table, the item a page is under, which lights the nav and draws the trail; `Navigation/ActingRole*.cs` is the acting
role (§ Acting role). `wwwroot/wombat.js` scrolls the lit item into the sidebar's view. **No other CSS framework.** No MudBlazor, no Radzen, no Bootstrap components (the grid file is optional — `.form-grid` below is native CSS grid and does not need it).

`Components/App.razor` links every first-party stylesheet and script through `@Assets["…"]` (`href="@Assets["app.css"]"`), which resolves to the content-hashed URL (`app.<hash>.css`) that `MapStaticAssets` serves with an immutable year-long cache. An edit changes the URL, so a deploy never pairs a new page with a cached old stylesheet. A new stylesheet or script is linked the same way, never by a bare path; `Hosting/AppAssetUrlTests` fails on a bare one (T175).

**The fonts (2026-09-27, T335, flow 01).** `app.css`'s `@font-face` rules load them from `/fonts/…`, which the CSP's
`font-src 'self'` admits; nothing is fetched from a font host. Both faces are under the SIL Open Font License 1.1 and are
served as files beside the application, never compiled into it: W-011 accepts that as aggregation. The rules for
vendoring them:
- **Source Sans 3** is Adobe's release 3.052R (github.com/adobe-fonts/source-sans, the latest release on 2026-09-27),
  the variable upright and italic files from `WOFF2/VF/` in its WOFF2 zip, byte for byte. They are identical to the
  repository's `WOFF2/VF/` files at the tag. They carry weights 200 to 900. The TrueType-flavoured ones are used, not
  the CFF2 ones.
- **Its licence reserves a name.** Upstream's `LICENSE.md` reads "Copyright 2010-2022 Adobe (http://www.adobe.com/), with
  Reserved Font Name 'Source'". Under the OFL's Reserved Font Name clause, a subset, converted or otherwise changed file
  is a Modified Version and may not be served as "Source Sans 3". So never trim or convert these files; vendor a newer
  release whole. `Design/TypographyTests` pins each file's SHA-256 to the release's. `SourceSans3-OFL.txt` is that
  `LICENSE.md`, whole.
- **Fraunces** (T089's wordmark face) reserves no name. `Fraunces-OFL.txt` is the project's own `OFL.txt`
  (github.com/undercasetype/Fraunces), identical at its master branch and its 1.000 release tag.
- A new face comes with its licence file in the same folder. `Design/TypographyTests` fails on a `.woff2` with no
  licence beside it.

## Design tokens

> **Amended 2026-09-27, T335, flow 01:** the round-3 token sheet (`design/flows/01-shell/round-3/R2-Tokens.dc.html`),
> which also closes T322's contrast faults. Changed: the success, warning and danger colours, the input border and the
> focus ring. New: `color-scheme`, `--on-fill`, `--link-hover`, `--scrim`, the three shadows, the `--nav-*` set, the
> radii, `--motion-fast`, `--font-body` and `--font-mono`. Removed: `--accent-color` and `--info-color`, which nothing
> read. Every colour is now written in one notation (N3).

Defined at `:root` in `app.css`. These are the **only** colours, radii, shadows and durations allowed: no colour is
written anywhere else in `app.css`, except inside a quoted SVG data URI (the select's chevron, the alert icons' masks)
and a system colour under `@media (forced-colors: active)`. `Design/StylesheetRuleTests` fails on any other.

```css
:root {
  color-scheme: light;                              /* dark mode is later (W-011) */

  --font-body: "Source Sans 3", "Segoe UI", system-ui, sans-serif;
  --font-mono: Consolas, "Courier New", monospace;
  --font-display: "Fraunces", Georgia, "Times New Roman", serif;  /* the wordmark only */
  --font-display-settings: "SOFT" 0, "WONK" 1;

  /* Page */
  --primary-color:    rgb(44 62 80);                /* #2C3E50 emphasis ink, a dashboard's figure */
  --secondary-color:  rgb(45 108 223);              /* #2D6CDF the one action colour; the header rule; info's edge */
  --on-fill:          rgb(255 255 255);             /* text and icons on a filled button */
  --background-color: rgb(248 249 250);             /* #F8F9FA the page */
  --surface-color:    rgb(255 255 255);             /* cards, tables, dialogs, and .btn-outline's fill */
  --text-color:       rgb(51 51 51);                /* #333333 body, and the words on every tint */
  --muted-text:       rgb(104 111 119);             /* #686F77 help, labels, subtitles */
  --link-color:       rgb(11 92 171);               /* #0B5CAB links, breadcrumbs */
  --link-hover:       rgb(8 74 138);                /* #084A8A a link under the pointer */
  --border-color:     rgb(222 226 230);             /* #DEE2E6 hairlines only, never a control's edge */
  --input-border:     rgb(123 132 141);             /* #7B848D a control's edge (was #CED4DA) */
  --focus-ring:       rgb(45 108 223);              /* #2D6CDF the ring on a light ground (was #3498DB) */
  --header-bg:        rgb(241 243 245);             /* #F1F3F5 table heads, skeleton, code, the reference block */
  --hover-bg:         rgb(248 249 250);             /* row hover, the progress track */

  /* Semantic: an edge, an icon, a dot, a fill or a button, never words on its own tint */
  --success-color:    rgb(26 115 64);               /* #1A7340 (was #27AE60) */
  --success-bg:       rgb(232 245 233);             /* #E8F5E9 */
  --warning-color:    rgb(154 84 0);                /* #9A5400 (was #FD7E14); the error bar's edge */
  --warning-bg:       rgb(255 248 225);             /* #FFF8E1 */
  --danger-color:     rgb(184 50 42);               /* #B8322A (was #E74C3C); validation text too */
  --danger-bg:        rgb(255 245 245);             /* #FFF5F5 */
  --info-bg:          rgb(243 248 255);             /* #F3F8FF; its edge is --secondary-color */

  /* Overlay and shadows */
  --scrim:            rgb(0 0 0 / 0.35);            /* a dialog's backdrop */
  --shadow-color:     rgb(0 0 0 / 0.1);
  --shadow-raised:    0 1px 3px var(--shadow-color);   /* cards, tables, forms, the signed-out cards */
  --shadow-dialog:    0 10px 25px rgb(0 0 0 / 0.25);   /* the reconnect and confirm dialogs */
  --shadow-bar:       0 -1px 2px rgb(0 0 0 / 0.2);     /* the error bar */

  /* Dark chrome: the sidebar, the phone bar, the signed-out bar */
  --sidebar-gradient-start: rgb(5 39 103);          /* #052767 */
  --sidebar-gradient-end:   rgb(58 6 71);           /* #3A0647 */
  --nav-text:         rgb(215 215 215);             /* #D7D7D7 an item at rest */
  --nav-text-strong:  rgb(255 255 255);             /* the current and hovered item, the role's name, the brand, the bar's controls */
  --nav-group-label:  rgb(185 195 224);             /* #B9C3E0 group headings, "Acting as", the switch's and toggle's edges */
  --nav-active-bg:    rgb(255 255 255 / 0.32);      /* the current item; #556C98 at the gradient's start */
  --nav-hover-bg:     rgb(255 255 255 / 0.1);       /* a hovered item */
  --nav-brand-bg:     rgb(0 0 0 / 0.4);             /* the brand cell at the sidebar's head */
  --nav-divider:      rgb(255 255 255 / 0.18);      /* the rules under the role head, above the personal links and the menu's foot */
  --nav-focus-ring:   rgb(255 255 255);             /* every focusable control on dark chrome */

  /* Shape and motion */
  --radius-sm: 4px;     /* nav rows, skeleton, a field's warning */
  --radius-md: 6px;     /* controls, buttons, alerts */
  --radius-lg: 8px;     /* cards */
  --radius-xl: 12px;    /* tables, forms, dialogs */
  --radius-pill: 999px; /* badges */
  --motion-fast: 150ms; /* a button's dim, a card's lift, a nav item's hover */

  /* Spacing scale: use these, not raw rem values */
  --space-xs:  0.25rem;
  --space-sm:  0.5rem;
  --space-md:  1rem;
  --space-lg:  1.5rem;
  --space-xl:  2rem;
  --space-2xl: 3rem;
}
```

**Rules:**

- Add a new token before hard-coding a colour, a radius, a shadow or a duration anywhere else.
- `primary-color` is ink / heading accent. `secondary-color` is for actions: buttons, links, the focus ring. Do not mix
  them up.
- **A semantic colour is never words on its own tint.** An alert's and a badge's words are `--text-color` on the tint,
  and the kind's colour is the edge, the icon or the dot (T322). The one semantic colour used as text is
  `--danger-color`, for a refusal or an error on a light ground (`.validation-message`, `.text-danger`).
- **Text on a filled button is `--on-fill`**, never `--surface-color`. Dark mode will change one and not the other.
- **A translucent token is valid only over the ground it was measured on.** `--nav-active-bg`, `--nav-hover-bg`,
  `--nav-brand-bg` and `--nav-divider` are for the sidebar's gradient; `--scrim` is for a dialog's backdrop.
- **`--nav-text` on `--nav-active-bg` is forbidden** (3.66:1 at the gradient's start). The current item's words are
  `--nav-text-strong`, and its cue is the 3px white bar and weight 600, not the fill (D4): at 0.32 the fill is 2.67:1
  against a plain item.
- **The two rings.** `--focus-ring` is 2.90:1 on the gradient's start, so every focusable control on dark chrome (the
  brand link, the menu toggle, nav links, the switch, the account link and Sign out at 390px, the signed-out bar's Sign
  in) takes `--nav-focus-ring`, set in that chrome's own stylesheet.
- The sidebar gradient tokens and the `--nav-*` set are read by the shell's stylesheets (`NavMenu.razor.css`,
  `MainLayout.razor.css`) only.
- `--hover-bg` equals `--background-color`, so a row's hover shows only on a surface (N3).
- The invalid-field stripe is not a token: `inset 4px 0 0 var(--danger-color)` (§ Form system).
- Radii are the five tokens, and the trajectory chart's round key swatches' 50% (the status dots' too, until T400
  retired them). Shadows are the three tokens (T357 removed `.detail-card--interactive` and its unnamed hover lift).
- If the palette changes, only `:root` changes, and the tables below are recomputed.
- Not tokens, never shipped: the sheet's canvas-only colours (#5B6068 and #E6E8EB behind the reconnect boards, the
  `.slot` stripes of a placeholder card, the phone list's scroll fade and drawn scrollbar, the disc drawn for the mark).
  The mark is `/brand/wombat-mark.svg`, an `<img>`, never recoloured.

### Contrast

Every pair the design system paints meets WCAG 2.1 AA: text 4.5:1; a control's edge, the focus ring and a meaningful
mark 3:1 (1.4.3, 1.4.11). `Design/ContrastTests` computes every figure below from `app.css`'s `:root`, and fails when a
pair falls short or a figure here differs from its computation. So change a token, then correct this table from the
test's message.

**The method.** WCAG 2.1 relative luminance on the token values. A translucent colour is blended over the ground it
actually sits on, unrounded, before it is measured. The sidebar's gradient is interpolated in sRGB, as a browser
interpolates a gradient of `rgb()` colours, and sampled at 21 points from its start (#052767) to its end (#3A0647); the
worst sample is the one that must pass, and the table prints the start, the middle and the end. The worst is the start
in every row.

**Where these differ from the token sheet.** The sheet rounded each blend, and the gradient's middle, to whole channels
(#03173E, #201657) before measuring; this table does not. So the brand cell is 17.52 (sheet 17.56), a hovered item at
the start 10.62 (10.58) and `--nav-text` at the middle 11.09 (11.11): the three the round-2 review named (N2). Several
other middle and end figures move in the second decimal. Every verdict is the same.

Page (each pair on a solid ground):

| Foreground / ground | Needs | Ratio |
|---|---|---|
| `--text-color` on surface · background · header-bg | 4.5 | 12.63 · 11.99 · 11.36 |
| `--text-color` on the success · warning · danger · info tints | 4.5 | 11.23 · 11.89 · 11.81 · 11.84 |
| `--muted-text` on surface · background · header-bg | 4.5 | 5.09 · 4.83 · 4.57 |
| `--muted-text` on the success · warning · danger · info tints | 4.5 | 4.52 · 4.79 · 4.75 · 4.77 |
| `--link-color` on surface · background · header-bg | 4.5 | 6.70 · 6.36 · 6.03 |
| `--link-color` on the success · warning · danger · info tints | 4.5 | 5.96 · 6.31 · 6.27 · 6.28 |
| `--link-hover` on surface | 4.5 | 8.91 |
| `--primary-color` on surface | 4.5 | 10.98 |
| `--on-fill` on secondary · success · danger (the filled buttons) | 4.5 | 4.86 · 5.88 · 5.95 |
| `--secondary-color` (an outline button's label and edge) on surface · background | 4.5 | 4.86 · 4.61 |
| `--danger-color` (validation text) on surface · background | 4.5 | 5.95 · 5.65 |
| `--input-border` on surface · background · header-bg | 3 | 3.80 · 3.60 · 3.42 |
| `--input-border` on the success · warning · danger · info tints | 3 | 3.38 · 3.58 · 3.55 · 3.56 |
| `--focus-ring` on surface · background · header-bg | 3 | 4.86 · 4.61 · 4.37 |
| `--focus-ring` on the success · warning · danger · info tints | 3 | 4.32 · 4.57 · 4.54 · 4.55 |
| Tint edges and icons: success · warning · danger · info (`--secondary-color`) on their tints | 3 | 5.23 · 5.43 · 5.56 · 4.55 |
| Neutral badge: text · edge on header-bg | 4.5 · 3 | 11.36 · 3.42 |
| Progress fill on its hover-bg track: secondary · success (complete) | 3 | 4.61 · 5.58 |
| Reconnect bar: secondary on its header-bg track | 3 | 4.37 |
| Error bar: text · the warning edge and icon on warning-bg | 4.5 · 3 | 11.89 · 5.43 |
| `--border-color` on surface (a hairline, never a control's edge) | none | 1.30 |

Before T322: the semantic colours as text on their tints were 2.55 (success), 2.42 (warning) and 3.57 (danger); white
on the success and danger buttons 2.87 and 3.82; validation text 3.82 on white; the ring 3.15 on white and 2.99 on the
page; an input's edge 1.49 on white; the ok and warn dots 2.87 and 2.57; a complete progress bar 2.73.

Dark chrome (the gradient's start · middle · end; a translucent token blended over it first). The phone bar is the
gradient's start as a solid, the phone menu's foot its end, and the signed-out bar the same gradient laid at 90deg, so
the gradient rows hold for it too:

| Foreground / ground | Needs | Ratio |
|---|---|---|
| `--nav-text` on the gradient | 4.5 | 9.78 · 11.09 · 11.25 |
| `--nav-text-strong` on the gradient (the brand, the role name, the signed-out bar's text) | 4.5 | 14.07 · 15.96 · 16.19 |
| `--nav-group-label` on the gradient (group headings, "Acting as", the switch's and the toggle's edges) | 4.5 | 8.00 · 9.08 · 9.21 |
| `--nav-text-strong` on `--nav-active-bg` over the gradient (the current item) | 4.5 | 5.27 · 5.73 · 6.08 |
| `--nav-text` on `--nav-active-bg` over the gradient | 4.5 | 3.66 · 3.98 · 4.22 (forbidden) |
| `--nav-text-strong` on `--nav-hover-bg` over the gradient (a hovered item) | 4.5 | 10.62 · 12.06 · 12.64 |
| `--nav-focus-ring` on the gradient | 3 | 14.07 · 15.96 · 16.19 |
| `--nav-focus-ring` on the current item (`--nav-active-bg` over the gradient) | 3 | 5.27 · 5.73 · 6.08 |
| `--nav-text-strong` on `--nav-brand-bg` over the gradient's start (the brand cell) | 4.5 | 17.52 |
| Phone bar (the gradient's start, solid): `--nav-text-strong` · `--nav-group-label` · `--nav-focus-ring` | 4.5 · 4.5 · 3 | 14.07 · 8.00 · 14.07 |
| Phone menu foot (the gradient's end, solid): `--nav-text-strong` · `--nav-group-label` · `--nav-focus-ring` | 4.5 · 3 · 3 | 16.19 · 9.21 · 16.19 |

The tables measure the tokens. `Design/ContrastTests` also reads the rules the shell's scoped stylesheets paint with
(`NavItemLink.razor.css`, `NavMenu.razor.css`, `MainLayout.razor.css`) and measures each pair on the ground it sits on:
the current item's words and bar on its fill, an item at rest and hovered, over the whole gradient; the switch, its edge,
Change role's options and the role head; the phone bar's brand, role and toggle on the gradient's start; the open menu's
name, Sign out and its edge on the gradient's end. So a rule that pairs the wrong tokens fails, not only a token that
changes (2026-09-27, T335, flow 01; the review of the t335 branch).

## Logo & brand assets (T089)

The Wombat mark is a stylised wombat face (white, on a navy→blue gradient disc) emerging from a darker
"burrow" mound. Source-of-truth SVGs live in `wwwroot/brand/`:

- `wombat-mark.svg` — the round mark, transparent corners. Used in the nav brand lockup, the login card,
  and as `favicon.svg`. This is the canonical vector logo; render it as an `<img>` (it is multi-colour, so
  it is **not** an `Icon.razor` glyph and does not use `currentColor`).
- `wombat-tile.svg` — a full-bleed, opaque square variant (same face, no transparent corners) used only to
  rasterise the OS app-icon tiles.

Raster fallbacks (generated from `wombat-tile.svg`, in `wwwroot/`): `favicon.ico` (16/32/48),
`apple-touch-icon.png` (180), `icon-192.png` / `icon-512.png` (PWA, `purpose: any maskable`). The head links
+ `site.webmanifest` + `theme-color` (`#2c3e50`) are wired in `Components/App.razor`.

**Lockup:** mark + `Wombat` wordmark in Fraunces 500 (§ Typography). White on dark chrome (`.brand`, in
`MainLayout.razor`); `--primary-color` on light (`.account-brand`). To re-skin, regenerate the four raster files from the
tile SVG and keep the mark/tile colours in sync with `:root`.

**The brand cell** (2026-09-27, T335, flow 01; D3, R2-Shell-*). The sidebar's head is a 56px cell on `--nav-brand-bg`,
the full sidebar's width, that is itself the link home: the mark as a 32px `<img alt="">` and the wordmark at 1.6rem,
which names the link. On a phone the same link starts the phone bar, the mark at 28px and the wordmark at 1.4rem, and on
the signed-out bar it is the mark at 32px. The mark is never recoloured and never an `Icon.razor` glyph.

## Typography

> **Amended 2026-09-27, T335, flow 01:** the body face is Source Sans 3 (W-011, § Files that own the design system),
> with line heights, inherited control fonts (T328) and tabular figures in tables.

```css
body {
  background-color: var(--background-color);
  color: var(--text-color);
  font-family: var(--font-body);   /* "Source Sans 3", "Segoe UI", system-ui, sans-serif */
  line-height: 1.5;
}

button, input, select, textarea { font: inherit; }   /* T328 */

h1 { font-size: 1.5rem;  font-weight: 600; line-height: 1.25; margin-bottom: var(--space-md); }
h2 { font-size: 1.25rem; font-weight: 600; line-height: 1.25; margin-bottom: var(--space-sm); }
h3 { font-size: 1.1rem;  font-weight: 600; line-height: 1.25; margin-bottom: var(--space-sm); }
h4 { font-size: 1rem;    font-weight: 600; line-height: 1.25; margin-bottom: var(--space-xs); }
h5 { font-size: 0.9rem;  font-weight: 600; line-height: 1.25; margin-bottom: var(--space-xs); }
@media (max-width: 640.98px) { h1 { font-size: 1.375rem; } }

.header-container    { …; margin-bottom: var(--space-lg); padding-bottom: 0.75rem; }  /* the page header, below */
.header-container h1 { margin: 0; }
.page-subtitle { font-size: 0.9rem; color: var(--muted-text); margin: var(--space-xs) 0 0; }
.dashboard-card-title { …; margin-top: 0; margin-bottom: var(--space-sm); }
.clinic-table  { font-variant-numeric: tabular-nums; }
.font-mono, .code-block { font-family: var(--font-mono); }
code { font-family: var(--font-mono); font-size: 0.875em; }   /* every bare <code> (T338) */
```

Page `<h1>` is `1.5rem`, not bigger, and `1.375rem` below 641px, as every 390px board sets it. Pages use `PageHeader` (section below) to keep the subtitle + action slot consistent. Do not render a lone `<h1>` in a page — reach for `PageHeader`.

**Two exceptions, from flow 02** (2026-09-28, T339; R3-Spec § Typography, E8):

- **The auth card's heading is the page's `<h1>`**, and it is `2rem` at desktop and `1.5rem` below 641px (`.account-form-container
  h1`). A page on the auth card (sign in, sign out, link, forgotten password, reset password, register) has no `PageHeader`; its card's
  heading is its one `<h1>`. Until T339 it was an `<h2>`, so those pages had none. The MSF respondent's wide card keeps
  an `<h2>` a state (§ Anonymous static page).
- **My account's card titles are `<h2>` at the h3 size, 1.1rem** (`.my-account-card h2`): under the page's `<h1>` they are
  the next level, so no level is skipped. Elsewhere a `.detail-card`'s title is still an `<h3>`.

**The page header is spaced as the boards draw it** (2026-09-27, T335, flow 01; the review of the t335 branch; R2-Shell-*,
R2-Landing-*, R2-Detail-*, R2-Error-*). The heading has no margin of its own in the header, the subtitle keeps its own
0.25rem under it, the rule (2px `--secondary-color`) is 0.75rem under them, and the page begins `--space-lg` (24px) under
the rule. A dashboard card's title (`.dashboard-card-title`, an `<h2>`) has no top margin. Until the review the heading
kept the browser's top margin (0.67em) and 1rem under it, the rule sat 1rem under the subtitle, and the page began 2rem
under the rule. **This reflows every page**: every header loses the heading's two margins and 4px of padding, and the
page begins 8px closer to the rule.
`Design/StylesheetRuleTests` and `Design/NarrowLayoutTests` hold it. The phone boards draw the rule 10px under the
heading and the page 16px under it; the build keeps 12px and 24px at every width.

The scale, from the token sheet:

| Use | Size / weight |
|---|---|
| The wordmark | Fraunces 500, 1.6rem in the sidebar (2.4rem on the sign-in card) |
| h1 · h2 · h3 (card titles) · h4 · h5 | 1.5 · 1.25 · 1.1 · 1 · 0.9rem, all 600; h1 1.375rem below 641px |
| The auth card's h1 | 2rem, 600; 1.5rem below 641px (T339, E8) |
| Body | 1rem, line height 1.5 |
| A nav label | 0.9375rem; 600 when it is the current item |
| A nav group's label | 0.8125rem, 600, sentence case |
| A subtitle | 0.9rem, `--muted-text` |
| Small text | 0.875rem |
| A badge | 0.75rem, 600 |
| A button | 0.95rem, 600; `.btn-sm` 0.85rem |
| A dashboard's figure | 2rem, 700, `--primary-color`, line height 1 |
| Code | `--font-mono`, 0.875rem (`.code-block`); a bare `code`, 0.875em of its line (T338) |
| A time | always with its zone: "2026-09-26 15:14 SAST" |

- **Sentence case throughout.** A nav label, its page's `<h1>`, its breadcrumb and the stem of its tab title are the same
  words ("Activity inbox · Wombat").
- **Controls take the body's font** (T328). Before, a textarea rendered in the browser's monospace and a select in
  Arial, and a `<button class="btn">` stood shorter than an `<a class="btn">` beside it. `font: inherit` carries the
  family, the size and the line height, and a class that sets its own size (`.form-control`, `.btn`) still does. The
  builder's JSON textareas keep their own monospace.
- **Tables set their figures in columns.** Source Sans 3's default figures are tabular already (every digit is 472
  units wide in 3.052R); `tabular-nums` holds the fallback faces to the same.
- **A control is 38px tall**: a 24px line between 6px of padding and its 1px edge (`.form-control`, `.form-select`,
  `.search-input`; `min-height: 2.375rem`). With the old 12px padding, the body's 1.5 line height would have made it
  50px; before T335 it was about 44px.
- **The type change reflows every page** (the round-2 review, S22(d)). Source Sans 3 sets narrower than Segoe UI, and
  the 1.5 line height is taller than `normal`: a table row, a card and a list grow a few pixels, and a label may fit on
  one line where it wrapped.

## Layout grid (the shell)

> **Rewritten 2026-09-27, T335, flow 01** (R2-Shell-*, R2-Phone-*, R2-Sidebar-Scroll, R2-Tokens' shell figures; review
> S11, S12, D3, D9). Until then the shell was ClinicAssist's: a `.top-row` over the page and a `.navbar-toggler` menu.

`MainLayout.razor` is the whole frame, one DOM at every width, and `MainLayout.razor.css` lays it out. The shell reads no
database: the name is the `display_name` claim and the role the cascaded acting role, so a page drawn in a database
outage, the error page's, still has its frame (S7); signed out, when the rerun could not check the sign-in (§ System
pages). `Navigation/MainLayoutTests` holds it, and reads every component the rendered shell holds for what it has
injected, `@inject` and `[Inject]` alike: only `NavigationManager` and `IJSRuntime` (the review of the t335 branch; the
scan had read the three files' `@inject` lines alone).

**The chrome is one `<header>`, the page's banner** (2026-09-27, T335, flow 01; the review of the t335 branch): the brand,
the phone bar's acting role and Menu toggle, the navigation (`<nav aria-label="Main">`) and the account row. Until the
review the brand and the account row sat outside every landmark. The header is `.sidebar`, a real box at both widths, so
no landmark relies on `display: contents`, which some screen readers drop a landmark for; `<main>` is its sibling.

```
from 641px                                          below 641px, folded        below 641px, open
+--------------+-----------------------------+      +------------------------+ +------------------------+
| .brand 56px  | .account-row, the top bar   |      | brand  Acting as [Menu]| | brand           [Close]|
+--------------+   name  [Sign out]  56px    |      |        Trainee         | +------------------------+
| role head    +-----------------------------+      +------------------------+ | role head, switch      |
+--------------+ main > article              |      | main > article         | | .nav-list (scrolls)    |
| .nav-list    |   trail, PageHeader, @Body  |      |   trail folded to its  | |                        |
| (scrolls)    |                             |      |   parent, PageHeader,  | +------------------------+
| 250px, full  |                             |      |   @Body                | | .account-row: name,    |
| height       |                             |      |                        | | Sign out (pinned foot) |
+--------------+-----------------------------+      +------------------------+ +------------------------+
```

- **From 641px** `.page` is a grid: `var(--sidebar-width)` (250px, written once in `:root`) beside `minmax(0, 1fr)`, and
  a first row of 56px, the top bar's, over the page.
  - **The sidebar** (the header) is a sticky, full-height flex column (`height: 100vh`), so its gradient (180deg,
    `--sidebar-gradient-start` to `-end` at 70%) runs the window's height whatever the list's length (S12). In it: the
    brand cell (§ Logo & brand assets), the role head, and the list, which alone scrolls (§ The NavMenu).
  - **The top bar** is the account row, the header's last child, `position: fixed` over the grid's first row, from
    `var(--sidebar-width)` to the window's right edge: in the banner, and where it was when it was a sticky row of the
    grid (until the review of the t335 branch). Light (`--surface-color`), 56px, over the page. Right-aligned: the
    person's name, a link to My account at least 32px tall (T328: it was 21px), then one Sign out, an outline small
    button with its icon. The name is the display-name claim, the whole of it in the link, so it is the link's
    accessible name and its title; the bar cuts it at 28 characters (`max-width: 28ch`) with an ellipsis. An account
    with no name shows its email, cut the same way. On My account the name is the current page: `aria-current="page"`
    and a 3px `--secondary-color` underline (R2-Rules § 3).
- **The page is drawn afresh by a navigation to the address shown** (T433). `<main>`'s `<article>` is keyed (`@key`) by a
  count of the circuit's navigations whose address, whole, is the one already shown: the router answers such a navigation
  by handing the page it has the same parameters, so a list read in `OnInitialized` kept what it read when its own menu
  item was pressed. A change of query is not one of them (a filter, a tab: the page answers it), and a same-page `#anchor`
  never reaches the circuit. No page needs code of its own for it.
- **Below 641px** the header is a grid of its own: the bar's row (brand, role, toggle), the panel's and the foot's.
  - **The phone bar**, on `--sidebar-gradient-start`, solid (the header's ground): the brand, "Acting as" over the role's
    label (right-aligned, at most 120px wide, two lines at most, never cut: the bar grows), and the Menu toggle.
  - **The toggle is CSS only** (S11). A visually hidden checkbox, `#nav-toggle`, is the first child of `.page`, so every
    part of the shell is its later sibling or inside one. It is keyed by a count of the circuit's navigations (`@key`,
    bumped on every `LocationChanged`): every navigation replaces it, unchecked, so the next page does not open under the
    menu, a navigation to the page shown included (the lit item tapped, the brand tapped on Home), which a key by path
    kept open (the review of the t335 branch). Its `<label>`, in the header, is the 44px target, "Menu", or "Close" with
    the menu open. It carries no `aria-expanded`: the checkbox is the control, and its checked state is what a screen
    reader hears. The ring goes on the label, through `#nav-toggle:focus-visible ~ .sidebar .nav-toggle-label`. From
    641px both are `display: none`, so the checkbox is no tab stop.
  - **Open**, the menu takes the page's place: the bar shows the brand and Close, then the panel (the role head, the
    switch at 44px, the list with 44px rows, which scrolls), then **the account row pinned at its foot** on
    `--sidebar-gradient-end` (D9), the name whole and wrapping, and Sign out at 44px. It is the same element and the
    same Sign out form as the desktop top bar, placed by CSS: there is one Sign out in the DOM. The header takes the
    window's height (`100dvh`), so the list scrolls between the head and the foot, and `:has()` lets the page shrink to
    it (without `:has()` the page keeps its `100vh`, a little more on a phone whose address bar shows).
- **Signed out** (the static pages a visitor reaches): a gradient bar only (90deg), with the brand and a Sign in link
  (32px, 44px on a phone), and no navigation.
- **The page has a side gutter at every width** (T226): the account row and `article` pad their sides by `--space-md`
  (16px) outside any media query, and from 641px by `--space-xl` (32px) on the left and `--space-lg` (24px) on the right.
  Until T226 the phone width had none, and a page's header and cards ran from the screen's edge to its edge.
  `Design/NarrowLayoutTests` pins it.
- **The page begins under the bar by the article's own padding** (2026-09-27, T335, flow 01; the review of the t335
  branch), `main > article`: 16px, 24px from 641px, as every board's content column. Until then the heading's browser top
  margin was the only space above a page; the heading has none in the header now (§ Typography). A trail stands at the
  article's top, 16px above the header (§ Breadcrumbs), and the signed-out system card keeps its 80px under the bar
  (`.system-card-page` pads 56px and the article 24px; below 641px the article's 16px alone).
- **Every focusable control on dark chrome takes `--nav-focus-ring`** (S13): the brand, the toggle's label, the nav
  rows, the switch and Change role, the phone menu's name and Sign out, and Sign in. The page's ring is 2.90:1 on the
  gradient's start. The brand cell's ring is inset (`outline-offset: -4px`), since the cell runs to the window's edge.
- Below the layout, outside its `AuthorizeView`, a fixed `#blazor-error-ui` bar shows when a page's circuit fails, with
  Reload and Dismiss; from 641px it starts at `var(--sidebar-width)`, beside the sidebar, and below it spans the width.
  It is § The reconnect dialog and the error bar (2026-09-27, T335, flow 01); until then it was ClinicAssist's, copied
  verbatim.
- **In a Windows contrast theme** (`@media (forced-colors: active)`; the review of the t335 branch) a box-shadow is not
  painted, and both of the shell's current-page cues were box-shadows. The lit nav item's 3px bar is a 3px `CanvasText`
  left border, the row's left padding giving back its width (`NavItemLink.razor.css`), and My account's underline is a
  3px `CanvasText` text underline (`MainLayout.razor.css`). `Navigation/MainLayoutTests` holds both.

### Stacking

> **Added 2026-10-12, T361, flow 07** (round 2 review 14, 15; round 3 items 14, 15; T356).

- **`.sidebar` takes `z-index: 10` from 641px** (`MainLayout.razor.css`), so its fixed top bar paints above every
  positioned element of the page: a `.table-container`, a chart, the committee review's sitting bar. Below 641px the
  phone bar is not fixed and takes none. Dialogs open in the top layer, above both; the error bar keeps its 1000.
- **A sticky page bar takes `z-index: 1`**: the committee review's chair's sitting bar, from 641px, under the sidebar and
  above the page's tables. `Design/StylesheetRuleTests` fails any `z-index` of 10 or more in `app.css`.
- **`scroll-padding-top` covers the top bar and any stuck page bar**: from 641px `html { scroll-padding-top: calc(56px +
  var(--sitting-bar-h, 0px)); }`. `--sitting-bar-h` (`:root`, 0px) is the chair's stuck bar's height, measured by
  `js/sticky-offset.js` (a ResizeObserver on `.sitting-bar:not(.sitting-bar--reader)`, from 641px; 0 for a reader's bar
  and with none). The page's focus targets (its headings with `tabindex`, its result region, its snapshot lines) carry
  `scroll-margin-top` too, so no focused element is ever hidden under the top bar or the chair's bar (WCAG 2.4.11).

## The NavMenu

> **Rewritten 2026-09-27, T335, flow 01** (the pick, variation A with C's breadcrumbs; R2-Rules; A-Spec; review S7–S12,
> S21, D3–D5, D8; T331). Until then the nav was the union of every role held, in Title Case, with My Account, Data Rights
> and Logout written out and five `/placeholder/` stubs.

`NavMenu.razor` renders one `<nav aria-label="Main">`: the role head, then the acting role's links, then the personal
links under a rule. What it offers is `Navigation/NavItems.For(acting role, claims)`, which `MainLayout` builds and
cascades; it is declared once, in `NavItems.cs`, so a page has one label and one icon wherever it is offered (T178).

**One acting role at a time, never the union.** The links are the acting role's (§ Acting role). Access is the union of
the roles held and never changes: a page outside the acting role's links still opens, with nothing lit, and following a
link never switches the role (R2-Rules § 1).

**The role head** (R2-Rules § 4, R2-Phone-Bars). "Acting as" and the role's label (`WombatRoleLabels`), one layout that
wraps: the label and the role on one line where they fit, the role under it where not, never cut.
- **Two roles held:** one "Switch to {label}" link under it.
- **Three or more:** a native `<details>` "Change role" that lists "Switch to {label}" for each other role held, in
  `DashboardPriority.Order`. No script, so it works on a static page too.
- Every switch is `ActingRoleSwitch.Url(role)` with no return address, so it lands on the new role's Home, and carries
  `data-enhance-nav="false"`: a full page load (§ Acting role). Only held roles are offered.
- **No role** (a former trainee, D8): no head and no switch; the list starts under the brand. A Pending trainee reads
  "Acting as Pending trainee", like any role.
- The phone bar shows "Acting as" and the role too, while the menu is folded (§ Layout grid).
- `RoleSwitchTests` holds the head.

**The links.** Home first. A label is its page's `<h1>` and the stem of its tab, in sentence case (D10);
`NavMenuAuthorizationTests` holds each label to its page's `<PageTitle>`. Up to 8 of the acting role's links, Home
counted, the list is flat; more than 8, it is grouped under headings that are not links. The personal links (My
progress, My data rights) sit under their own rule and are not counted (2026-10-05, T358, flow 06, E2: until then they
were, and the Coordinator's eight would have been grouped). A heading is a `<p>`, not a heading element (the page's
`<h1>` is its first heading), and names its `<ul>` through `aria-labelledby`. Only the Administrator's (16) and the
Institutional admin's (14; 15 until T392 merged Curriculum adoptions into Curricula, flow 15, Q1) are grouped.

Each row is what that acting role is offered, in menu order: "Heading: links" for a group, `;` between groups.
`NavMenuAuthorizationTests` builds the menu for every row and fails when the two differ, so a change to the nav is a
change to this table.

| Acting role | Links |
|---|---|
| Administrator | Home; Platform: Scheduled jobs, Audit log, SSO mappings, Data rights requests; Organisations: Institutions, Colleges; People: Users, Invitations; Catalogue: EPAs, Curricula, Activity types, Entrustment scales; Reviews: Decisions due, Committee reviews, Decision panels |
| InstitutionalAdmin | Home; People: Invitations, Trainees, Assessors, Users; Curriculum: Curricula, EPAs, Activity types, Entrustment scales; Reviews: Decisions due, Committee reviews, Decision panels, Entrustment decisions; Access and audit: SSO mappings, Audit log |
| CollegeAdmin | Home, Specialities, EPAs, Curricula, Activity types, Entrustment scales |
| SpecialityAdmin | Home, Programme trainees, Waiting for assessors, Decisions due, Committee reviews, Decision panels, Entrustment decisions |
| SubSpecialityAdmin | Home, Programme trainees, Waiting for assessors, Decisions due, Committee reviews, Decision panels, Entrustment decisions |
| CommitteeMember | Home, Programme trainees, Committee reviews, Decision panels |
| Coordinator | Home, Programme trainees, Waiting for assessors, Decisions due, MSF campaigns, Committee reviews, Decision panels, Data rights requests |
| Assessor | Home, Activity inbox |
| Trainee | Home, Log an activity, My activities, MSF reports, My committee reviews, Export portfolio |
| PendingTrainee | Home |
| No role | Home |

A pending trainee is offered Home alone (D55): nothing is filed before admission, so there is nothing to list.

Flow 06 (2026-10-05, T358; R2-Menus; Q7, C10) gave the four roles that watch the programme its pages: Programme
trainees for all four; Waiting for assessors for the three that chase it, not the Committee member, whose work is not
chasing; Entrustment decisions for both speciality admins, who reached it until then only by address; and Decision
panels for the Coordinator, whom the list admitted with no item (Step 2.32), read-only as before.

**The personal links**, last, under a rule, are the person's rather than the role's, so they are offered whatever the
acting role (D8):

| Personal link | Offered to |
|---|---|
| My progress | a holder of the Trainee role or of a trainee record (the `trainee_record` claim, current or ended, T252): exactly whom its page's policy, `TraineeOrFormerTrainee`, admits. A graduate acting as Assessor sees it. |
| My committee reviews | a holder of a trainee record who does not hold the Trainee role (T403, flow 19, B1), beside My progress: a graduate or a withdrawn registrar, whatever role they act as now, opens the list and the review the ratification mail links to (Q18) from the menu. A holder of Trainee has it among the Trainee's own links, so acting as another role they are offered it under neither, and the list and the review are under My progress for them. It lights itself, and a review of theirs is under it: Home › My committee reviews › the review. |
| Export portfolio | a holder of a trainee record who does not hold the Trainee role (T379, flow 13, Q2): a former trainee, whatever role they act as now (R3-H01, R3-H03). A holder of Trainee has it among the Trainee's own links, so acting as another role they are offered My progress and My data rights only (N3). It lights itself and draws no trail (F4). My authorisations and My activities are pages under My progress, reached from Home and from My progress's "Your record:" line. |
| My data rights | everyone signed in |

**What the nav never holds.**
- **No link to an unbuilt page.** The placeholder page and its five stubs are gone (the review's S22e): Recent
  activities and System were dropped; flow 06 built Programme trainees, and Waiting for assessors in Stalled activities'
  place (T358); the STAR review queue is not restored, Entrustment decisions, the programme's register of STARs, taking
  its place under its own label. `NavMenuAuthorizationTests` fails on a `/placeholder/` link and on a page that answers
  one.
- **No Sign out and no My account:** the account row carries both (§ Layout grid).
- **No link the acting role cannot open.** `NavMenuAuthorizationTests` judges every rendered link against its page's
  `[Authorize]`, through the app's own policies, for every acting role. So the Coordinator is not offered Invitations,
  the speciality admins are not offered Curricula, a Committee member is not offered Decisions due (T131 slice 6), and a
  Pending trainee is offered only what admits one (T141).
- **No page twice, and no two links with one name,** for any acting role, personal links included (T178). That is why the
  trainee's own reviews are "My committee reviews" beside the staff's "Committee reviews", and the queue of other
  people's requests is "Data rights requests" beside everyone's own "My data rights".

**The current item** (R2-Rules § 3; S9; T331). At most one item is lit. `NavItemLink` is a plain link, not `NavLink`, so
no address prefix lights anything: `Navigation/NavOwners.Lit` decides, from the page `Routes` cascades (its `RouteData`),
the acting role and the menu.
- **A list lights itself**, with `aria-current="page"`: the page shown is the page of an item the menu offers.
- **A page under a list lights its owner** for the acting role, with `aria-current="true"`: the first row of the owner
  table below naming the role, when the menu offers that item.
- **Where the acting role has no owner, nothing is lit.** "Lights Home" is retired.
- **My account, Change password, the sign-in pages, the anonymous static pages and the failure pages light nothing**
  (`NavOwners.Outside`). On My account the account row's name carries `aria-current="page"`.
- **A page that draws Page not found in its own place lights nothing** (T358, build review D1): a registrar, a roster or
  an EPA that is not the caller's to read is no page at all, so its owner is not lit either. The page tells the shell
  through its header (`PageHeader`'s `Page="typeof(NotFound)"`), which hands it to the `PageDrawn` that `Routes`
  cascades; `NavMenu` lights by the page drawn before the routed one. `ActiveNavItemTests` mounts the menu beside each
  of Programme trainees, a programme trainee and an EPA page drawn as not found, and asserts nothing is lit.
- Lit, the row takes the class `active`: the `--nav-active-bg` fill (.32, D4), `--nav-text-strong`, weight 600 and a 3px
  inset bar on its left. The bar and the weight are the state's cue; the fill is 2.67:1 against a plain row.
- **An owner is named only for a role its page admits.** So Access denied, drawn at the address of a page that refused
  (D6), has no owner for the acting role, and the refusal lights nothing. `ActiveNavItemTests` holds every row to its
  page's `[Authorize]` and to the role's menu, renders every routable page for every acting role, and fails on a page
  that is neither an item's page, in the table, nor outside the rule. It also renders the real `Routes`, signed in,
  across navigations in the circuit (Home lit; Change password lighting nothing under Home › My account; Home lit again),
  which fails without the `RouteData` cascade `Routes.razor` wraps the page in (the review of the t335 branch).

The owner table (`NavOwners.Table`): a page, and the item it is under for each acting role. A role not named has no owner
there, and its trail is Home › the page (§ Page-level patterns).

| Page | Lit item, by acting role |
|---|---|
| An activity (`/activities/{id}`) | Assessor: Activity inbox · Trainee, Pending trainee: My activities · Speciality and Sub-speciality admin, Coordinator: Waiting for assessors, however the activity was reached (T358) |
| A registrar's progress (`/programme/trainees/{id}`) | Committee member, Speciality and Sub-speciality admin, Coordinator: Programme trainees; its trail Home › Programme trainees › the registrar's name (T358) |
| A committee review | Committee member, Coordinator, Speciality and Sub-speciality admin, Institutional admin, Administrator: Committee reviews (the trainee reads theirs on My committee reviews; the page does not admit them) |
| Schedule a review (`/committee/reviews/new`) | Coordinator, Speciality and Sub-speciality admin, Institutional admin, Administrator, the five that schedule: Committee reviews; its trail Home › Committee reviews › Schedule a review, whichever page's Schedule opened it (T364, flow 08, Q1). Not the Committee member: the page does not admit them |
| A decision panel | Administrator, Institutional admin, Speciality and Sub-speciality admin: Decision panels. Not the Coordinator: the panel's page does not admit them, and an owner is named only for a role the page admits, so they read the panels on the list, which lights itself (T358, D4) |
| An MSF campaign, `/msf/reports/{id}`, `/msf/coverage` | Coordinator: MSF campaigns (T331) |
| A data-rights request | Coordinator, Administrator: Data rights requests. Its crumb is the request's id once loaded (R2-Rules § 3). R2-Rules also names the requester, under My data rights: that row was dropped, since the page admits only Administrator and Coordinator, so the owner table may not name the requester's role (the review of the t335 branch) |
| A College's specialities and sub-specialities, and their edit pages | College admin: Specialities · Administrator: Colleges (T331). Since T394 (flow 16, Q1) the specialities are one tree, a section each, and a speciality's old Sub-specialities address sends to its section; both light the same owner |
| A College | Administrator: Colleges |
| An institution, New institution (`/admin/institutions/new`) | Administrator: Institutions. Creating one is the Administrator's alone (`InstitutionCreate`, T376, S12). Their own institution's record has no owner: its trail is Home › ‹name› |
| An EPA, an activity type, a curriculum's items | Administrator, College admin, Institutional admin: EPAs, Activity types, Curricula |
| A curriculum | Administrator, College admin: Curricula |
| `/admin/curriculum-progress` | Administrator: Curricula (a link on Curricula, now that Home's Maintenance card is dropped) |
| `/admin/adoptions` | Administrator, Institutional admin: Curricula. No menu item since T392 (flow 15, Q1): adoption is on Curricula, and the address sends there |
| An entrustment scale | Administrator: Entrustment scales. The list admits the College admin and the Institutional admin read-only (T394, flow 16, D57); a scale's own page is the Administrator's |
| Invite a person (`/admin/invitations/new`) | Administrator, Institutional admin: Invitations; its trail Home › Invitations › Invite a person (T373, flow 11, Q1) |
| A user | Administrator, Institutional admin: Users. Its Users crumb returns to the filtered Users page it was opened from (`?back=`, read only through `PeopleLinks.SafeUsersReturn`, an allow-listed return: the Users path with Users' own parameters, rebuilt; anything else is `/admin/users`; T376, flow 12, S6; `PageHeader.OwnerHref`) |
| A trainee's profile | Institutional admin: Trainees |
| The staff export, Export ‹name›'s portfolio (`/portfolio/export/{userId}`, `ExportTraineePortfolio`) | Institutional admin: Trainees; its trail Home › Trainees › ‹name›'s programme › Export portfolio, the middle crumb to the profile · Committee member, Speciality and Sub-speciality admin, Coordinator: Programme trainees; its trail Home › Programme trainees › ‹name› › Export portfolio, the middle crumb to the registrar's page. The middle crumb is the page's (`PageHeader`'s `Trail`, M4), linked to the preferred profile; none while it reads, when it failed, or for a person with no profile. The Administrator, offered neither, has nothing lit: Home › Export portfolio. Its own component, apart from the own export, so it lights its owner by route, never the caller's own Export portfolio, even for a member of staff who holds a trainee record (T379, flow 13, S2, Q27) |
| `/admin/assessors/edit` (the old assessor form's route, which leads to the person's page, T376 S10) | Administrator, Institutional admin: Users; its trail Home › Users › User |
| Admit ‹name› (`/admin/trainees/admit`) | Institutional admin: Trainees; its trail Home › Trainees › Admit ‹name›. The Administrator, whose menu has no Trainees, has nothing lit and the trail Home › Trainees › Admit ‹name›, the Trainees crumb given by the page (`PageHeader`'s `Trail`; T373, flow 11, M04b) |
| An audit entry | Administrator, Institutional admin: Audit log |
| The job run history | Administrator: Scheduled jobs |
| My authorisations | every acting role, and none: My progress, a personal link (`UnderAPersonalLink`), lit where the menu offers it, so for a Trainee and a former trainee; its trail Home › My progress › My authorisations (T379, flow 13, Q3; R3-R08). Until T379 the Trainee's alone, as its policy was |
| My activities (`/activities/mine`) | every acting role, and none: My progress (`UnderAPersonalLink`), for a former trainee, whose menu has no My activities; its trail Home › My progress › My activities (T379, flow 13, S18; R3-R07). A Trainee's menu offers it, so for them it lights itself |
| A trainee's review (`/committee/my-reviews/{id}`) | My committee reviews wherever the menu offers it: the Trainee's own link, and a former trainee's personal link (T403, flow 19, B1); its trail Home › My committee reviews › the review ("2026 S2 annual progression review") (T366, flow 09, F8) · else My progress (`UnderAPersonalLink`), for a Trainee acting as another role; its trail Home › My progress › the review. Both owners name no role, and the shell lights the first the menu offers (`NavOwners.Lit`). The page and its list admit Trainee or former trainee (`TraineeOrFormerTrainee`, T403, flow 19, Q18), as My progress does, so a graduate opens the review the ratification mail links to; until T403 they admitted Trainee or Administrator, and the Administrator, who read nothing of their own there, reads the staff's Committee reviews |
| My committee reviews (`/committee/my-reviews`) | a Trainee's menu offers it, and a former trainee's personal links (T403, flow 19, B1), so for both it lights itself · a Trainee acting as another role: My progress (`UnderAPersonalLink`); its trail Home › My progress › My committee reviews (T403, flow 19, Q18) |
| Their MSF report (`/msf/my-reports/{id}`) | Trainee: MSF reports; its trail Home › MSF reports › the report ("Default MSF, released 2026-10-14"). The page and the list admit the Trainee role or a trainee record (`TraineeOrFormerTrainee`, T404), as My progress does, so the report-released mail opens for a graduate; for anyone whose menu offers no MSF reports, both are under My progress. Each reads nothing that is not the caller's own (T369, flow 10, S6) |

Entrustment decisions is not in the table: for both speciality admins it is a list the menu offers, which lights itself
(T358, R2-Menus m5); for every other role it admits, the Institutional admin's Home link included, it is under no list,
its trail Home › Entrustment decisions: flow 09 kept it so (T366, Q10).

MSF coverage (`/msf/coverage`, T210) is reached from the MSF campaign list's header, an outline "MSF coverage" link
(`#msf-coverage-link`) beside New campaign. The link is not offered to someone who holds Trainee, whom the page shows no
programme (`GetMsfProgrammeCoverageQuery.ShowsNoProgrammeTo`).

**The list scrolls** (S12, R2-Sidebar-Scroll): `.nav-list { flex: 1 1 auto; min-height: 0; overflow-y: auto; padding: 4px
8px 8px }` under the fixed brand cell and role head, rows 28px (44px on a phone) and 4px apart, so a 2px ring at a 2px
offset never meets the next row, and the padding keeps the first and last rings inside the scroll edge. It takes no
tabindex: Tab walks its links and the browser brings each into view. The lit item is scrolled into view
(`wombat.revealCurrentNavItem`, in `wombat.js`, keeping 8px of the list around it, the rows' `scroll-margin-block`): as a
static page loads, after an enhanced navigation, when the phone menu opens, and from `NavMenu` after the circuit's first
render, which replaces the prerendered list, or when a navigation lights another item. Only the list scrolls, never the
page. The scroll is decoration: `NavMenu` catches its call failing whatever the cause (the circuit gone, a script error,
the call cancelled), since a failure left to the renderer would end the circuit (2026-09-27, T335, flow 01; the review
of the t335 branch; `ActiveNavItemTests`).

**Styles.** Every colour is a `--nav-*` token (R2-Tokens: text at rest `--nav-text`; the current and hovered item, the
role's name and the bar's controls `--nav-text-strong`; headings, "Acting as" and the switch's edge `--nav-group-label`;
rules `--nav-divider`), and every control's ring is `--nav-focus-ring`. Each item's icon is the shared
`<Icon Name="…" />` (§ Icons), a Lucide glyph named in `NavItems.cs`. Every class in `NavMenu.razor` and
`NavItemLink.razor` is theirs or app.css's (T266).

New items go in `NavItems.cs` and in this table, and a new page that is not an item's goes in the owner table
(`NavOwners`), not anywhere else.

## Button system

> **Amended 2026-09-27, T335, flow 01:** every button is at least 36px with a 1px edge, filled ones take `--on-fill`,
> and `.btn-outline` is filled with the surface (S16).

Class order is **`.btn .btn-sm .btn-{variant} [spacing utilities]`**. The sizing comes before the variant.

```css
.btn            /* border-box, 1px solid transparent edge, min-height 2.25rem (36px), padding --space-xs --space-md,
                   radius --radius-md, 0.95rem / 600, hover filter:brightness(.95) over --motion-fast */
:focus-visible  /* 2px --focus-ring outline, offset 2px: every focusable element's (§ Accessibility) */

.btn-primary    /* bg and edge --secondary-color, text --on-fill (4.86:1) */
.btn-success    /* bg and edge --success-color, text --on-fill (5.88:1) */
.btn-danger     /* bg and edge --danger-color, text --on-fill (5.95:1) */
.btn-outline    /* bg --surface-color, edge and text --secondary-color (4.86:1) */

.btn-sm         /* min-height 1.75rem (28px), padding .125rem .625rem, font .85rem */
.btn-xs         /* min-height 1.75rem (28px), padding .15rem .4rem, font .7rem */
```

- **One height for the header's actions.** Every `.btn` carries a 1px edge, transparent unless its variant colours it,
  and is at least 36px, so a filled button and an outline one stand the same height, whether each is a `<button>` or an
  `<a>`. T328 measured them apart: the `<button>` kept the browser's control font and its `normal` line height, the
  outline button's 1px border made it 2px taller than a filled one, and an `<a class="btn">` sized its content box, not
  its border box as a `<button>` does, so its padding and edge stood on top of the minimum height. A long label may wrap; the padding keeps it clear of
  the edge.
- **`.btn-outline` is filled with `--surface-color`, never transparent.** Transparent, its label fell to 4.37:1 on
  header-bg and 4.32:1 on a success tint, and passed by 0.07 on the error bar's warning tint. With its own ground it is
  4.86:1 wherever it sits (the round-2 review, S16). `Design/ContrastTests` pins the fill.
- **Text and icons on a filled button are `--on-fill`**, never `--surface-color` (T322 made the success and danger
  fills dark enough for it: they were 2.87 and 3.82:1 under white).
- A small button (`.btn-sm`, `.btn-xs`) is at least 28px, over WCAG 2.5.8's 24px (T086).

**Rules:**

- Never use Bootstrap's `.btn-outline-primary` / `.btn-outline-success` / `.btn-outline-danger`. Use `.btn-outline` and let the tokens drive the colour.
- Row-level list actions (Edit, Delete) are `.btn .btn-sm .btn-outline`, wrapped in `<div class="actions-cell">` for a flex-gap cluster.
- The primary page action is `.btn .btn-primary` and lives in the `PageHeader` action slot, except on the committee
  review, where it lives in the sitting bar (T361, flow 07; § Committee agenda, "The sitting bar").
- Destructive actions open a `ConfirmDialog` first; the red `.btn-danger` only appears inside the dialog's footer.
- **A destructive action is an outline trigger named for its row; its filled danger button is in the `ConfirmDialog`
  only** (2026-10-23, T376, flow 12, S22; T264's users half). This supersedes § Detail page's filled Delete in the header.
  The user page's Remove… on a role ("Remove Committee member from Thandi Zulu"), Remove… on an institutional sign-in
  ("Remove the ‹provider› sign-in from Thandi Zulu") and Lock out… ("Lock out Thandi Zulu") are `.btn-outline` (the row's
  `.btn-sm`), each with `aria-haspopup="dialog"`; the dialog's safe button says what is kept ("Keep the role", "Keep the
  sign-in", "Keep access") and its danger button what is done ("Remove Assessor", "Remove sign-in", "Lock out Thandi
  Zulu"). An action that is unavailable is never `disabled`: `aria-disabled="true"` and `.is-unavailable`, its reason
  beside it by `aria-describedby` (the last way in's "The institutional sign-in is the account's only way in.").
- **Run now on a disabled job is unavailable, not disabled** (2026-11-11, T400, flow 18, R3-J02, T22): on Scheduled jobs
  the row's Run now stays in the tab order with `aria-disabled="true"`, described (`aria-describedby`) by "Enable it to run
  it." in a `span.muted.text-sm` beside the buttons (a span, not a p, so the actions cell's row does not open), and a press
  sends nothing. A page read before someone disabled the job still cannot run it: the dispatcher refuses a disabled job
  under the job's lock (`ScheduledJobRefusal`), and the refusal is a warning `Alert` (`role="alert"`) in the result region.
  The page's one result region is **above the list** (T5), and every action's answer takes the focus there: the result
  ("Ran ‹key›: Succeeded at ‹time› SAST."), the refusal (N7: it no longer leaves the focus on the button) and the failure
  (T23's fixed words, the first sentence bold, the cause to the log). While Run now's run goes it reads "Running…"
  (`aria-disabled`), the row's other actions natively disabled as T234 built them.
- **The programme's two ends are outline triggers in a section of their own** (2026-10-27, T379, flow 13, Q24, N13, S19):
  the trainee profile's End this programme, apart from Save profile, is the section itself (no form element). Mark
  complete… and Deactivate… are flow 12's role rows (`.role-rows`: the note, then the `.btn-outline .btn-sm` trigger,
  `aria-haspopup="dialog"`, `aria-describedby` its note, `#end-mc-note` and `#end-dc-note`). Mark complete's dialog
  confirms with the primary (a graduation is not a loss), Deactivate's with the filled danger button. Each dialog names
  the day, Mark complete's the address the email goes to, and what the end would take back for that day (a forecast, read
  when the dialog opens); the result is built from the count the command returns.
- **A registrar's leave is a section of its own on the running programme** (2026-12-04, T139), between Profile details
  and End this programme: `section.detail-card.user-section` "Leave", its result region first, a line saying leave moves
  the expected completion, then the recorded leave as flow 12's role rows (`.role-rows`: the kind as `.role-row-label`,
  "‹from› to ‹to›, ‹n› days" as `.role-row-note`, then an outline `.btn-sm` Remove named "Remove ‹kind› from ‹day›", no
  dialog: recording it again undoes it) or "No leave recorded." (`.muted`), then an `EditForm` named by its h3 "Record
  leave": First day of leave *, Last day of leave *, Kind of leave * (a select opening on "Choose a kind"), the primary
  "Record leave". The page checks each field is given, beside it; the command's refusal (overlap, outside the programme,
  archived) is the section's result. Profile details reads the expected completion out (`dl.form-group`,
  `dd.readonly-value#expected-completion-date`, the rule under it as `.field-help`): nobody types it. Admit reads it out
  as an `<output>` of the start, beside Training year's, and Current trainees' Expected completion cell is `.inv-when`,
  "includes ‹n› days of leave" under a date that holds leave.
- **A registrar's move to another curriculum version is asked first** (2026-11-02, T392, flow 15, Q8, Q20, decision 6):
  on the trainee profile, while the Curriculum picker differs from the pinned version, the submit reads "Save profile and
  move…" (`aria-haspopup="dialog"`) and the form's submit (the button, or Enter in any field) opens "Move ‹name› to
  ‹curriculum›?" on Cancel, its confirm the primary "Move and save"; no count is read before it, and the built result
  says what the replay checked. The line under the picker (`.submit-check`) says what a save does with the version chosen.
  The rebuild's Rebuild progress stays a primary that opens its dialog (Q16), its words with no "…" as R3-F02 draws them,
  and carries `aria-haspopup="dialog"` like every trigger that opens one (build review N7); its failure is fixed words in
  its result region, focused (S9).
- **An erasure is approved through its dialog** (2026-10-30, T387, flow 14, Q3, Q19, F5): on a submitted Erasure, Decide's
  Approve is "Approve and erase…", an outline trigger (`aria-haspopup="dialog"`) after Reject. Pressed, the note is
  checked first (refused, no dialog), then the forecast is read (`GetErasureForecastQuery`) and the `ConfirmDialog`
  "Erase ‹name›'s personal data?" opens on Cancel (`ConfirmDialog`'s action mode puts `autofocus` on Cancel unless the
  caller names a field's first focus, so a body that scrolls never takes it: review P5): "This cannot be undone." bold, what it ends (the account, any staff
  roles, the open reviews named at the caller's institution and counted elsewhere, the MSF campaigns, the person's other
  open requests, the programme) and what it keeps, its body scrolling inside the dialog (`.dialog-body--scroll`). The
  filled danger "Erase and approve" confirms; the result heads Decision once the dialog has closed.
- **A refusal found before any dialog stays beside its field** (T379, S19, Q21): the last day is checked when a trigger
  is pressed, by the rule the commands hold it to (`TraineeProfile.EndDayRefusal`); refused, no dialog opens, the
  refusal is a `div.validation-message role="alert"` under the field, named first by its `aria-describedby`, the input
  `aria-invalid`, the focus in it, the typed day kept. The command's own refusal at confirm shows in the same place (P07);
  a failure that is not a refusal is fixed words at the section's top, focused. No `RefusalSummary` for one field.
- **Every dialog's buttons stack at 390** (2026-10-20, T373, flow 11, M8; first on the MSF pages, T369, M10): below
  641px `.dialog-card .form-actions` is `flex-direction: column-reverse` and its buttons are 44px and the row's width. One
  general rule in `app.css`, since the top-layer dialog is outside every page wrapper, so a page's own class cannot reach
  it; flows 08's and 10's scoped copies folded into it. The DOM has the safe button first, so the action shows on top,
  the safe button last on screen and first in the tab order. A form-mode dialog's `.dialog-actions` already stacked by
  its own rule (T339); since the fix pass's P13 its buttons are 44px and the row's width too.
- **Every page header's actions take the row at 390** (T373, M9): below 641px `.header-container .actions-cell` is the
  row's width and each of its buttons 44px (`flex: 1 1 auto`), on every page, as Home's one action already was; flows
  08's and 10's scoped copies folded into it. The MSF list's two header actions still stack (`.msf-header`).
- **Cancel and Escape give the focus back to the dialog's opener** (2026-10-14, T366, D6). Safari and Firefox on macOS
  do not focus a clicked button, so the native dialog has nothing to return the focus to. `ConfirmDialog`'s script
  records the opener when the dialog opens (`document.activeElement`, else the element `ReturnFocusId` names; Lodge
  appeal's dialog and Remit's and Dismiss's name their buttons) and focuses it when Cancel or Escape closes the dialog. A
  close after a confirm leaves the focus to the caller, which puts it on its result. The field's first focus
  (`InitialFocusId`, below) waits for the dialog's render after it opens, so a field the caller has just drawn is there
  (R5).
- **Save's question gives the focus back to Save** (2026-11-05, T394, flow 16, D56, N20; fix pass S2). On an EPA stored
  active, Deactivate… opens the deactivation's dialog, and so does Save with Active unticked (the College, speciality and
  sub-speciality records did too until T401, which gave them the institution's Status section, below); on a curriculum version stored open, Hold back… and Save with Open for adoption unticked open one
  question naming who has adopted it (Q4, T6). Save then carries `aria-haspopup="dialog"`. Cancel and Escape return the
  focus to the control that asked: Save after Save, the trigger after the trigger. Each page passes it to
  `ConfirmDialog.ShowAsync(returnFocusId)` from the handler that opens the dialog, since `ReturnFocusId` is still the last
  render's at that moment (`ActionFocusTests.SavesQuestion_ReturnsTheFocusToSave`). No count is read in a deactivation's
  dialog (Q15); on the EPA no Reactivate button exists (ticking the box and saving reactivates).
- **A dialog that does not post is `ConfirmDialog`'s action mode** (2026-11-11, T400, flow 18, M1):
  `div.form-container > h2, p, div.form-actions`, Cancel first in the DOM and autofocused, the action after it; form mode
  is for a dialog holding a real form that posts. An institution's Deactivate… (the danger "Deactivate") and Reactivate…
  (the primary "Reactivate", `DangerAction=false`, "A new invitation can name it again. Its people and their records are
  as they were.") are each an outline trigger with `aria-haspopup="dialog"` in the record's Status section, the trigger
  the stored state allows and never the other (the picker rule); each opens on Cancel, Cancel and Escape return to the
  trigger, and the confirm sends its own command and moves the focus to the result. Save never asks: the record has no
  Active box (T400). A College's, a speciality's and a sub-speciality's record follow it since T401 (their own Reactivate
  commands; the dialogs' bodies are the records' own words).
- **A dialog with a field** (2026-10-14, T366, flow 09, M5). In the action mode a dialog may carry a field: the field,
  not the safe button, takes the first focus, and a refusal of the action shows inside the dialog, under the field, with
  what was typed kept; the dialog closes only on Cancel or success (the register's Revoke). `ConfirmDialog` takes
  `FieldContent` (the field, its refusal and counter, drawn after the body and outside the id that describes the dialog,
  so they are read once, as the field's; D9), `InitialFocusId` (the field's id, focused once the dialog is open) and
  `OnConfirmClosesWhen` (run in `OnConfirm`'s place; false keeps the dialog open); a dialog that sets none is as it was,
  and Lodge, Remit and Dismiss set none.
  The confirm button is never disabled for a blank field: pressed blank, the field's own message shows under it, named
  by its `aria-describedby`, and the field takes the focus (F3). Done, the result takes the focus once the dialog has
  closed (`OnClosed`).
- **Reassign… is a dialog with a picker** (2026-12-02, T359; CUSTOMIZATION.md § Reassigning a waiting request): on
  Waiting for assessors, after Send a reminder in the Waiting cell, an outline `.btn-sm` trigger with
  `aria-haspopup="dialog"`, named "Reassign ‹the row's link›, now with ‹assessor›". Pressed, the picker is read and the
  dialog "Reassign this request from ‹assessor›?" opens on the picker. Its safe button says what is kept ("Keep it with
  ‹assessor›"), and its confirm is the primary "Reassign". It follows the dialog-with-a-field rule above. The answer
  takes the focus in the page's one result region, above the list. On the activity page, its author's "Name another
  assessor" (T412) is a detail card under the status card with the same picker. It shows only while the person named
  can no longer be named.
- A destructive row action on a list (Withdraw on the MSF campaign list, T206) is one `ConfirmDialog` for the page,
  whose body names the row it was opened from and says what cannot be undone. The row's button carries an `aria-label`
  that starts with its visible label's word and names the row ("Withdraw: the campaign for …", T369): a column of
  identical "Withdraw…" buttons is otherwise indistinguishable to a screen reader. A second press while the action is in
  flight sends nothing (T234).
  Its result is an `Alert` with `Role="status"` (done) or `Role="alert"` (refused) inside a `.action-result` region
  (`tabindex="-1"`), which takes the focus in `OnAfterRenderAsync`, after the dialog has closed: the row's button may be
  gone, and while the modal is open nothing outside it can take the focus (T206 review).
- The same holds on a form page whose confirmed action removes the button that opened the dialog: Deactivate on the EPA
  page is offered only on an active EPA, so once it deactivates, its result takes the focus (T196 review). A refused
  deactivation leaves its button, and the dialog hands the focus back to it.
- **A button is never disabled by its own action while that action runs** (T234; T225 review). It has the focus, and a
  browser drops the focus of a button it disables, to the page body: until T234, Save on the EPA page and the action
  buttons of 25 other pages left `document.activeElement` on BODY. The action's in-flight flag, set before its first
  `await`, makes a second press send nothing (T202); the button may say what it is doing ("Saving..."). While it runs
  the button carries `aria-disabled="true"` (`InFlight.AriaDisabled(running)`, Components/Shared; T234 review), so a
  screen reader hears that it is unavailable: a changed label on the focused button is often not read.
  `.btn[aria-disabled]` looks unavailable and keeps its focus ring. Every other button the action would race is disabled
  while it runs. Where one flag serves several buttons, the page records which one was pressed (`OtherInFlight(action)`
  and `Running(action)` on the user page, the activity type builder, the jobs list and the committee review page; the
  row's id on the invitations, SSO mappings and data-rights pages). A `ConfirmDialog`'s confirm button is held to the
  same rule while its `OnConfirm` runs, and its Cancel is disabled then.
- **An action that is done moves the focus to its result** (T234), an `Alert` in an `.action-result` region
  (`tabindex="-1"`) where the page reports the result (at the top of a form page; under the button on the rebuild page,
  above the form on the export check, above the list on the jobs list since T400's T5), once the page has rendered it. A status that
  arrives on its own is often not read, and what the action changed may have taken its button away (a cleared choice, a
  closed row, a form rebuilt with what was stored, a swapped button). The shared `ActionResult` component
  (Components/Shared) is the region: the page puts its result alerts inside and calls `FocusAfterRender()` when the
  action is done. The older pages (EPA, trainee profile, curriculum items, the MSF campaign pages) hand-roll the same
  region with `OnAfterRenderAsync`. An action that leaves the page (a create, a clone) moves no focus: the next page has
  it.
- **An action that is a page load has its result arrive with the page** (T265): a form the browser sends itself, whose
  answer is the page again. Change password posts to an endpoint that sends the browser back with what happened; Verify
  on the export check is a GET form. The region is still `ActionResult`, given `FocusOnLoad` when the page is that
  answer, done or refused: it renders `autofocus`, which a static page needs, and focuses itself once a circuit has
  rendered, since that render replaces the HTML the browser focused (after the router's `FocusOnNavigate` has put it on
  the heading). The export check sends `check=1` with the hash, so a check opened from a link, which nobody pressed for,
  moves no focus.
- **A refused action leaves the focus where it was**: on its button, still there and enabled, or in the field Enter was
  pressed in. The refusal is a `danger` `Alert`, `role="alert"`, read at once, and the operator's next step is usually to
  correct a field and press again. Where the refusal itself leaves the pressed button gone or disabled, its result takes
  the focus too (the user page's Reset password, whose password is cleared either way). A refusal shown beside its button
  (the curriculum item editor's Add and Save, the panel page's Save committee) is read there.
- The exceptions are deliberate: the trainee profile's Deactivate and Mark complete move the focus to their result done
  or refused (below); the MSF campaign page keeps it on Open after a refused open, for the retry, and puts it in the email
  field after an invitee is added ("The MSF campaign page", below); the curriculum item editor moves it to the Add form's
  empty state after the Add that took the last EPA (§ Card system); and a certificate download (My authorisations) keeps
  it on the button pressed: the page shows no result of its own, and the browser's download says what it did. Refused ("The certificate could not be found.") or failed ("The
  certificate could not be made just now.", with Try again), its result is under its button, and takes the focus
  (2026-10-14, T366, flow 09, C19, T272).
  `ActionFocusTests` (bUnit) holds each action in its `Scenarios` table to the rule (running, done, refused), and the
  pages with their own tests (EPA, trainee profile, curriculum items, panel, new activity) are held there. A new action
  gets a scenario. A page-load action is not one, having no button whose action runs in a circuit: its page's own tests
  hold it (`Account/ChangePasswordPageTests`, `Portfolio/VerifyExportPageTests`).
- A destructive action on a form page that acts on a field (the trainee profile's Deactivate and Mark complete, which
  each record the "Last day in the programme", T209 review) is an `.btn-outline` in the form's actions row whose
  `ConfirmDialog` names the value it will record, what it does that cannot be undone (encounters observed after the day
  count towards nothing, including any already counted: T281 review), and says it cannot be changed afterwards. Its result goes to the page's
  `.action-result` region, which takes the focus once it has answered, done or refused. A refusal's `Alert` has an `Id`
  that the field names with `aria-describedby` (after its help, `FieldHelp.DescribedBy`) while the refusal stands; a
  refusal of anything else on the page (Save) carries no such id, and the field does not name it. A date field bounded by
  "today" defaults to today on the South African calendar (`QuotaCalendar.Today(TimeProvider)`), never the server's
  `DateTime.Today`. It carries no `max`: the field sits inside the page's `EditForm`, and the browser would then refuse
  Save over a field Save does not send. The server's refusal is the rule.

- **The activity type builder** (T398, flow 17; § Builder layout). Discard draft… asks (`ConfirmDialog`, its danger
  confirm "Discard draft"); Delete on a section or a field asks nothing; Publish saves the edits since the draft was saved
  first, then asks only when the saved draft has warnings, its dialog's confirm a **primary**, "Publish version 2" (S7),
  the header's Publish staying `btn-success`. Active newly unticked on a published type: Save draft asks "Deactivate ‹name›?"
  first, and Publish asks it before anything else (Q17); both carry `aria-haspopup="dialog"` while it holds; ticking Active
  back asks nothing. Publish off is `aria-disabled` with its reason beside it, and inert (S5).
  **Flow 21 (T420):** **buttons that fill an input**, "Fill with" under a move's Who moves it: a `div[role="group"]`
  `aria-labelledby` its visible "Fill with" span, each chip a `.btn-outline` named "Fill Who moves it with: ‹words›"; a
  press replaces the input's text, moves the focus into it, and reads "It replaced: ‹text›." until the next change (T6,
  N9). **A disclosure button**, Edit as JSON (§ Builder layout): `aria-expanded`, `aria-controls` only while its region
  exists, read on the server when it closes; Done and Close carry `aria-controls` to their editor, a closed Edit
  `aria-expanded="false"` alone (G2). **Three more `aria-disabled` reasons**: Add a credit rule without the form's EPA
  field setting, Edit as JSON held while the editor cannot write its JSON, and Move until a section is chosen; New from an
  existing type… with nothing to copy ("Nothing is published that you can copy.", T15). **Copy to a new type** is an
  `a.btn.btn-outline` that asks first only while the page holds unsaved edits. Delete on a state, a move or a credit rule
  asks nothing (Q8).

## Table system

Two classes, two uses:

- `.clinic-table` — the canonical list table. Header uses `--header-bg`, rows separate with `--border-color`, hover uses `--hover-bg`. Wrap every table in `<div class="table-container shadow">` for the rounded surface + horizontal scroll on narrow screens.
  Every `<table>` is one (the trajectory chart's table, once read only by a screen reader, is visible since T355), and
  carries no class app.css does not define: the entrustment decisions list was `class="data-table"` until T226, unstyled
  and 133px wider than the screen at 390px. `Design/NarrowLayoutTests` scans every page.
- `.table` — do not use. It renders as Bootstrap defaults. Delete every existing occurrence.

A list page is always:

```
PageHeader (title + subtitle + primary action slot)
search-container (search-grid with labelled .search-input fields)
table-container
  clinic-table
    thead (sticky, header-bg)
    tbody (rows)
PagerControls
```

`DataTable.razor` wraps this and takes column definitions via a `RenderFragment<TItem>`-per-column pattern. T010 builds the shell; T011 and T019 consume it.

**No list edits a row in place** (T392, flow 15, Q14, F3; it ends T323's edit row at 390px). T176's edit row, a
second row spanning the table with the item's form in it, went with the curriculum items page's last use of it: an item
is added and edited on a page of its own (`/admin/curricula/{Id}/items/new`, `…/items/{ItemId}`), for every caller, the
College's and the Administrator's too, and the list is the page. The item's page returns to the list with a one-shot
token (`CatalogueLinks`: `?added`, `?saved`, `?back`), which the list reads in the caller's scope, writes its own result
from, focuses (for `?back`, the row's Edit or View), and strips from the address. A list that must open a form for a row
opens the row's own page, or flow 12's note panel; never controls in the table.

**A row the caller cannot change** (T211). A list offers a row action only where the command behind it would accept it,
and a link only to a page that admits the caller and lets them act there. The page reads that from the query, never
from the caller's roles: each row carries the flag the command's own rule sets (`CurriculumItemDto.CanEdit`,
`CurriculumDto.CanEditCurriculum`, both from `CurriculumAdminScope`), and a page-level link is shown to those the target
page's policy admits (`IAuthorizationService` with that policy's name). A row with no action is not left blank: its
actions cell says why in a `.muted` span ("Set by the College"). Where whole groups of rows are read-only to the
caller, a standing `Alert` (`Role=""`) at the top says what they may and may not change there. An institution's own
item on a shared national list is marked under its title, `.muted .text-sm`, as the entrustment standing panel marks an
institution's own EPA. It names the owner to a caller whose reads span institutions ("Groote Schuur Hospital's own
item": an Administrator, T222), and says "Your institution's own item" to anyone else, every local item they read being
their own. The query decides which (`CurriculumItemDto.OwningInstitutionName`, cut by
`CurriculumAdminScope.NamesItemOwners`), never the page from the caller's roles. The EPA list marks an institution's own EPA the same way, "Your
institution's own EPA" or "Kgosi Kgari Teaching Hospital's own EPA" (`EpaDto.NamesOwner`, the same rule), offers Edit
only where `EpaDto.MayChange` (`UpdateEpa`'s rule) and says "Set by the College." in a national row's actions cell
(2026-11-02, T392, flow 15, Q3, F8: words, never a badge, on the admin lists and pages; the trainee's EPA page and My
progress keep theirs until T357).

**A column of actions that no row offers is not rendered** (T226), and a row with no action beside one that has says
why in a `.muted` span rather than leaving its cell blank. The committee agenda's chair-only Action column was the
first case (T213, T226; § Committee agenda). A cell's buttons sit in a
`div.actions-cell` inside the `<td>`, never `td.actions-cell`: a table cell made a flex box is no longer a table cell,
and its border no longer meets its row's. Every list page's buttons are in one since T266 (nine had `td.actions-cell`), and
every actions column's header is the `.visually-hidden` "Actions" below (26 headers on 24 pages were an empty `<th>`).
`Design/TableColumnClassTests` fails on either.

**Row actions on the curriculum items page** (T222, T392) follow § Button system: Edit (a link to the item's page) and
Remove… (a `ConfirmDialog` trigger, `aria-haspopup="dialog"`) are `.btn .btn-sm .btn-outline`, named by the item's EPA
(`aria-label="Edit PAED-001"`, `"Remove PAED-001"`), and, where the row names its owner, by whose item it is (`"Edit
PAED-099 (Groote Schuur Hospital's own item)"`, `RowNames.Distinct`). Since T223 two institutions may each hold an item of
their own on one EPA, and an Administrator reads both rows, so the EPA alone no longer names one button. A national row
that the caller may not change offers View, the item's page drawn as its record (a `dl.detail-list`, no form, its Back
carrying `?back=`; P2), beside "Set by the College." in the same `div.actions-cell`. Remove opens the page's one
`ConfirmDialog`, titled by its item ("Remove KGK-001 from Paediatric EPA Curriculum (11.2)?"), whose result takes the
focus in an `.action-result` region at the list's top once the dialog has closed. The dialog says whose trainees the item
stops measuring: a national item's in every institution that has adopted the curriculum, an institution's own item only
that institution's, named as the row names its owner (T222 review). **An actions column's header is a `.visually-hidden`
"Actions", never an empty `<th>`**: a header names the cells under it. A column of buttons that fits in its content's
width needs no `.col-actions`; the curriculum items table has no room for its 12rem.

**Every list's row actions name their rows** (T239). Until T239, 24 pages headed their actions column with an empty
`<th>`, and most offered a column of identical "Edit", "View" or "Open" buttons. Each row's button, and each link styled
as one, carries an `aria-label` that contains its visible label, and starts with it where the sentence allows, and names
the row in the page's words: "View the 2026 S2 review before General CCC", "Open Mini-CEX for Thandi Nkosi, PAED-003,
encounter date 2026-09-01", "Edit PAED-001 — Take a history", "Run now: msf-campaign-auto-close"; an "Up" reads "Move
field Notes up" (WCAG 2.5.3 asks that the name contain the label, so a speech-input user can say what they see). A plain
link whose own text is the row's words ("Mini-CEX") needs none. Where the list's key column is unique by rule (an
institution's, a College's or a scale's name, a job's key), the page names the row by it. Where it is not (a person's
name, a panel's, a review's period), `RowNames.Distinct` (Components/Shared) adds tie-breakers only to the rows that
would otherwise share a name, each repeating a column the row shows where it can: the email, a review's type, an
activity's state. A tie-breaker that says the same of every row sharing a name is not added to them, and rows that every
tie-breaker leaves alike are numbered in list order, "(1 of 2)", so no two names on one list are ever the same (T239
review: two drafts saved in one minute, or two panels of one name, read the same until then). `ReviewRowNames` and
`ActivityRowNames` are the committee's and the activity lists' wordings. The same holds outside tables: a user's roles
("Remove the Assessor role"), a review's staged decisions ("Remove the staged decision on PAED-003"), the builder's
sections and fields ("Move field Notes up", "Add field to section Request"), and each STAR's "Download certificate for
PAED-003". `Design/RowActionMarkupTests`
scans every page: no empty `<th>`, no `td.actions-cell`, and no button or `.btn` link in a `Row` fragment or a `tbody`
without a name of its own, which is an `aria-label` computed from the row (a fixed "Detail" names every row alike) that
contains the visible label. A column no row offers an action in is not rendered: the entrustment scales list shows its
Edit and Delete column to an Administrator only, and the decision panels list its Edit column only to a caller who may
manage one of its panels.

**Adoption is by rows** (T392, flow 15, Q1, Q7; round-3-check decision 8): an adopted curriculum version is a row with its
state for the institution ("Adopted on ‹date›", or "Superseded on ‹date›" over "‹N› registrars still on it"), never an
option; Curricula's "Open for adoption" lists, each with its own Adopt, only the open versions the institution has not
actively adopted, so Adopt is never offered for what it would refuse. An older version stays there (going back, Q21).
Adopt asks nothing when it supersedes nothing; any other is "Adopt…" and confirms first in a dialog (Q6).

**A picker offers exactly what the command it feeds accepts, and is asked again after every command that changes that**
(T195, T222). The curriculum item editor's EPA pickers leave out every EPA the curriculum already holds for the same
trainees, apart from the edited item's own, because the Add and Update commands refuse it (T223): a national item holds
its EPA for every institution, and an institution's own item holds it for that institution alone, so institution B's
picker still offers an EPA that institution A has as its own item, and the College's does not. The EPA field's help says
so, and so does the College's empty state: an EPA can be missing from its picker because an institution has it as its own
item, which the College does not read, and only that institution frees it. It names no institution and no EPA. After
each Remove the items page asks again whether an EPA is left to add (its add link, or the built empty line). **A refusal
of the EPA reads the picker again** (T222 review; T392): the likeliest one comes from a page that is out of date (an EPA
added in another tab), so the item's page asks its picker again and keeps the refusal under EPA (F4). A choice the new
answer no longer offers moves to one it does: the add's to the first EPA on offer, an edit's back to the item's stored EPA;
a refused add that leaves nothing to add puts its refusal at the head of the empty state (§ Card system).

**An EPA that is not in force** is marked beside its title, on the same line: "(inactive: not in force)" in a
`.muted` span on the curriculum editor, which admins read, and "(no longer in use)", the words the activity's own EPA
picker uses (`EpaOptionLabel`), in a `span.paused-mark` (muted, and never bold inside a heading; T355, C13) on the
surfaces listed here. The shared `EpaLabel` prints it: an activity's EPA cell on My activities and the Inbox (through
`ActivityEpaLabel`, T231), My progress's "No longer in use" group (`tr.is-paused`, never `.detail-card--paused`), an
EPA page's h1 and tab and its chart's heading, the rating trajectory headings on the committee review page, and the EPA
on the admin's entrustment decisions list, its revoke confirmation and My authorisations (T255). It renders no element of its own, so a heading's text, and its accessible name, carries the
mark. A page that names an EPA passes the flag its DTO carries (`EpaInForce`); the parameter is required. No other
surface marks it yet: the committee review page's sampling concentration list, its staged STARs (which say "No longer
fits" instead) and its evidence snapshot headings (frozen at Start) still print a bare "Code — Title".

A grid whose every row is always a set of inputs, such as a scale's levels on `EntrustmentScaleEdit`, is a different
pattern and keeps its controls in the cells. Each of them still needs an accessible name; a column header does not
give one. Name each by its column and its row, in the words the page uses (T198; T394, flow 16, R3-C02–C04): a rung's
Label by its order, `aria-label="Label of the rung in order 3"`, and its Description and buttons by its label,
`"Description of 3a"`, `"Move 3a up"`, `"Remove 3a"`, or by its order while the label is empty (`"Move the rung in order
2 up"`). Its order is the row's header (`th scope="row"`, S5), each descriptor a textarea (S4), and it is a `DataTable`
with `StackWide`, so it stacks from 900px down with the catalogue's other lists (S6). **On a scale anything uses** (T395,
Q16: the delete's seven uses, `EntrustmentScaleDto.InUse`) no rung moves or goes: the grid has no Up, Down or Remove
and no actions column, and "Rungs can be reordered or removed only while nothing uses this scale." sits above Add level;
adding a rung at the top and editing a label stay. A removed rung is kept until a save goes through, so a refusal that
an item needs it (Q6) offers "Put rung “…” back", which re-inserts it in its place with its id and focuses its Label
(S14); Q16's refusal reads the page again and offers nothing back. The table is
`clinic-table clinic-table--compact clinic-table--inputs`: the inputs' own padding spaces the row, and the row's text and
buttons centre on its inputs. Its rows take no hover tint, for the reason `.is-editing` rows take none. Its ordinal is
`.col-fit`, as narrow as its content. Its buttons are `.col-actions`, whose header is a `.visually-hidden` "Actions": the
column asks for 12rem, three small buttons on one line, and gets it before the inputs grow. Where the card is narrow the
buttons wrap, and the table scrolls only once they are stacked. The inputs share the rest. Not `.col-fit` for buttons:
at 1% the column shrinks to its widest button and stacks them. And not buttons held on one line: the scale editor then
scrolled sideways, with Remove out of view, at 390px and near 700 and 1000px (T198 review).

**A narrow grid of inputs stacks its buttons** (T226). The 12rem is claimed before the inputs grow, so in a narrow table
the inputs were left their headers' width: Label 39px and Description 83px on the scale editor at 390px, from 641 to
700px and from 941 to 1000px. So the grid's `.table-container` is a size container (`container: inputs-grid /
inline-size`, selected by `:has(> .clinic-table--inputs)`), and under 44rem its buttons' column is `width: 1%` after
all, the buttons stacked, and its cells' sides pad by `--space-xs`, since the inputs' own padding spaces them. A container
query, not a media query: the card's width is not the viewport's (two thirds of the row at 1000px, all of it at 900px).

**Why 44rem.** The buttons go on one line only where each input then still has the buttons' own 12rem: Label is 201px
in a 705px table, and 191px in a 688px one. The first threshold, 36rem, put them on one line at 1280px (a 581px table)
with Label 131px, too narrow for "Indirect supervision", and narrower than stacking gives at 1100px (152px). It was also
5px from the edge: a classic 15px scrollbar made the table 571px and stacked the buttons again (T226 review). At 44rem,
1280, 1366 and 1440px stack with or without a scrollbar (tables 571 to 688px, 16px or more under), and 1536 and 1920px
keep one line (742px and up, 38px or more over).

The scale editor's Label and Description inputs, measured in headless Chrome on a static copy of the page. Headless
Chrome draws no scrollbar; with a classic 15px one the table is about 10px narrower at two-column widths and 15px at
one-column widths, and each input about 5 to 9px.

| Width | Table | Buttons | Label / Description |
|---|---|---|---|
| 390px | 306px | stacked | 63 / 102 |
| 641px | 283px | stacked | 50 / 92 |
| 700px | 342px | stacked | 84 / 117 |
| 800px | 442px | stacked | 141 / 160 |
| 1000px | 395px | stacked | 114 / 140 |
| 1280px | 581px | stacked | 220 / 220 |
| 1440px | 688px | stacked | 274 / 274 |
| 1536px | 752px | one line | 227 / 227 |
| 1920px | 1008px | one line | 355 / 355 |

The rows are three buttons high below 44rem. At 641px, the narrowest two-column width, Label is still only 50px (42px
with a scrollbar): the table's narrowest is its headers' words and one button, which now fits the 283px the card has
there, where it was 11px wider. Anything wider needs a stacked layout per level, which is a redesign.

**Many columns.** A table's narrowest width is its columns' longest words plus 2 × `--space-md` of padding per column.
Nine columns spend 288px on padding alone. The curriculum items table needed 1018px against the 907px its container has
at 1280px, and nothing in it was too wide. `.clinic-table--compact` halves the cell padding (a spanning cell keeps the
full padding, because it holds a form). That brought the table to 874px. Reach for it on a table of eight or more
columns, and on a grid of inputs.

A column of long text (a title, a list of names) is `.col-wrap`, on its header and every one of its cells. When the table
is short of room it gives way first: its lines wrap, then a long word breaks inside itself (`overflow-wrap: anywhere`),
down to a floor, and only then does the table scroll sideways. So its longest word no longer sets the table's narrowest
width; the floor does. The header sets the floor, 4rem of text (5rem with `.col-wrap--wide`). Without one the column
fell to a letter a line, 30px wide at 1024px (T198 review). The header also asks for a share of the table, 14% (20%
with `--wide`). A share, not a length: a length would hold the column there on a wide screen while every other column
grew.

That is a trade, not a free gain. A static render of the curriculum items table (the fifteen v11.1 items; T198), whose
EPA column is `--wide` and whose Tools column is not:
- Its narrowest width is 794px, down from 883px, so it has 113px to spare at 1280px (a 907px container), up from 24 in
  the same render (T176 measured 33 on the live page).
- No word breaks at 1280px, but with 5px to spare: the EPA column is 168px, and "neurodevelopmental" needs 163. Below
  about 1272px that word breaks, where the old table fitted down to about 1257px and then scrolled.
- By about 1168px both columns are at their floors (96px and 80px with padding), and many words are broken. Below that
  the table scrolls.
- At 1440px every column is within 10px of its old width. At 1920px the EPA and Tools columns are narrower than they
  were, 309px and 216px against 374px and 276px: they hold their share, and the other columns take the rest.

Measure a table at 1280px against the longest real values before adding a column.

```css
.clinic-table--compact /* cell padding --space-sm; a td[colspan] keeps --space-md (T176) */
.clinic-table--inputs  /* a grid whose every row is a set of inputs: cells centre vertically (T198) */
.is-editing            /* on a clinic-table row: the item open for editing and its form row below (T176) */
.col-wrap              /* th and td of a long-text column: overflow-wrap anywhere; the th asks for 14%, floor 4rem (T198) */
.col-wrap--wide        /* with .col-wrap on the th: asks for 20%, floor 5rem (T198) */
.col-fit               /* th and td of a column as narrow as its content, on one line: an ordinal, a code (T198) */
.col-actions           /* th and td of a row's buttons: asks for 12rem, one line of three; they wrap when short (T198) */
@container inputs-grid /* under 44rem, a .clinic-table--inputs stacks its buttons (width 1%) and pads cells by xs (T226) */
```

No inline `style="width:…"` on a table's cells. A column's width is one of the classes above.

**A list that must stack at 900px** (2026-10-14, T366, flow 09, S8) writes its table with both stack classes
(`.clinic-table--stack .clinic-table--stack-wide`), as flows 06 and 08 write theirs; `DataTable`'s `Stack` is the 641px
one. Since T373 (2026-10-20, flow 11, S16) `DataTable` has the wider mode too: `StackWide` writes both classes and the
explicit roles `Stack` gives, and a row that needs a note under it writes a second `<tr>` from its `Row` fragment. A
stack-wide table's row buttons are 44px from 900px down, on every page (`.clinic-table--stack-wide .btn`; flows 08's and
10's scoped copies folded into it). My authorisations' No longer in force and the STAR register are written so, and so are
their MSF reports list (T369, flow 10, M2) and the MSF campaign list (seven columns and up to three buttons a row; build
review D2). MSF coverage's two grids never stack: each scrolls inside its own named,
focusable region, the one exception to "nothing scrolls sideways" at 390px (T369, S13).
`DataTable`'s `Class` adds the caller's class after the system's (2026-10-30, T387, flow 14: `data-rights-table` on the
queue, Your requests and Corrections recorded). The data rights queue stacks from 1100px, not 900px (Q23): beside the
sidebar its six columns, seven for the Administrator, have no room from 901 to 1100px, so the stack-wide rules are
repeated for `.data-rights-requests` under a 1100px query, its row buttons 44px.
**The catalogue's tables stack from 1024px, Curricula and the items from 1150px** (2026-11-05, T394, flow 16, round 3 S1,
check decisions 1 and 2): the EPA list, Colleges and each section of the College's tree are stack-wide tables stacked by
one 1024px query in flow 16's shared part (the builder's "Moves, as saved" with them until flow 21), since their columns overflowed between 901 and about 975px. A curriculum's items
(six compact columns, 691 to 744px wide), Curricula (756px for the Administrator in a 717px container at 1025px) and the
activity types list (T398, its Published, Draft and Status one word each, `.col-fit--wide`: 779px, 62px over at 1025px) stack by
a 1150px query (1100px until the replay: at the appendix's end an institution's Curricula, with an adoption and a
superseded version, ran 17px past its container at 1101px). Flow 18's lists join them (2026-11-11, T400, C1): Institutions
(`.institutions-page`), Scheduled jobs (`.jobs-page`) and the audit log (`.audit-page`) the 1150px stack, Run history
(`.job-runs-page`) the 1024px one, each class in all seven selector lists of its block, as **a readability choice, not an
overflow fix** (S8, R3-0-spec-3 § 10): above 945px none of their natural tables overflows (Run history's needs 573 to
579px), but at 1151px Institutions' Contact email runs over three lines and a job's description over four beside short
cells; below 945px the stack also keeps the audit log and the job lists in their containers. A stacked row never scrolls, and its row actions are 44px.
**The builder's workflow tables stack from 1150px** (2026-12-02, T420, flow 21, S3): States, Moves and a reader's
"States, as saved" and "Moves, as saved" (`.workflow-readout .clinic-table--stack-wide`), since Mini-CEX
(Paediatrics)'s Moves with the writer's Fields required and row actions need 760px and the card gives 742px at 1100.
Stacked, the table is laid out fixed to its container (the hidden header's columns had widened it 23px at 390), each
cell labelled by `data-label`, its buttons 44px. A state's or move's key under its name breaks only where it would
overflow (S4). **A row that holds its editor** is two rows, the row and the next row's spanning cell, both
`tr.is-editing`; the open row's stripe (`--secondary-color`) reaches a `th` first child, a refused row
(`tr.is-refused`) carries the danger stripe on its first cell, a refused open row shows danger; stacked, the stripe
moves to the row; in forced colours a 4px CanvasText border, an open row's Highlight (R1, scoped to
`.workflow-readout`, so AgendaTable's open line is unchanged). These tables are hand-written, not `DataTable`.
On the job lists Job is the row's header (`th scope="row"`, S7): on Scheduled jobs the key over its description in
`.person-cell`, on Run history the key alone; `.people-page`'s row-header rules paint both, so no rule is new. A time in a
cell breaks only between its day and its hour (`<span class="nowrap">2026-11-10</span> <span class="nowrap">21:41:44
SAST</span>`); **on Scheduled jobs, Run history and Home's health sentences a time never breaks** (one `.nowrap`,
`<span class="nowrap">2026-11-10 21:41:44 SAST</span>`: the replay's A.2.1 found every Last run and Next run over two
lines at 1280 beside a band, while the description beside them had room to wrap, and Run history's Started split so
beside a failed run's error), and a run's error under its badge is drawn whole and breaks anywhere rather than widen the table (T1).
On Run history a key does not break at its hyphens from 1151px (`white-space: nowrap` on the row header), where the
narrowest table, the longest key (246px) beside Started's 202px, Duration, Status's badge and Ran by's longest word, needs
774px of the container's 828; from 1025 to 1150px (702-827px) it breaks at its hyphens again, so the table stays in its
container with a 200-character error. From 1200px Ran by's header holds `min-width: 9rem`, so a two-word name ("Demo
Administrator", 135px) stays on one line and the error wraps in what Status keeps (241px at 1280; the narrowest table
826px of 877 at 1200). The replay had found, at 1280 with an error, "entrustment-decision-" over "expiry", every Started
over two lines and "Demo Administrator" over two.
**While a row shows an error or a failure's words, that column asks for a share of the table** (2026-11-11, T400's
build sweep): Scheduled jobs' Last run 25%, Run history's Status 30%, the audit log's Result 20% (`:has()` on the table,
the header by its place), as round 3 drew them (R3-J08, R3-R07). A share is not a floor, so the narrowest table and the
stacks' edges are unchanged; without it the text's max-content took the column to 326-463px at 1280 and broke the keys,
descriptions, cron lines and command names of every other row over three to seven lines beside that column's empty band.
The audit log's Action is `.col-wrap` with **no share** (`width: auto`; its 7rem floor and break kept for a narrow table):
at 14% it held 144px at 1280, where a command's name broke over three lines beside When's and Person's empty bands.
The build's sweep (900 to 1100px in 25px steps, each table's `scrollWidth` against its container's `clientWidth`) set
the edges. Where the tables are tables, a column of one word, a date or a count (the scales' Levels; the
EPA list's Status and Edit; the College's Curricula's Effective, count and Status) is `.col-fit--wide`, which fits its
content from 1025px only, so a stacked row at 390px still wraps (Colleges' Short code, Status and Created and the tree's
Status are `.col-fit`, which fits at every width); the text columns take
the room (the replay's states passes found names on three lines and dates broken at a hyphen beside 200-600px columns
holding one word). An institution's Curricula keeps the shared widths: its Items sentence needs the room.
The three data-rights tables (T387, M5, M6, F10): each a `DataTable` with `StackWide` and the explicit roles, its row
header a `th scope="row" role="rowheader"` drawn in the cell's weight (`.data-rights-table tbody th[scope="row"]`), with
no rule under it once stacked (review P7): Your requests' Submitted, the queue's Requester (`.person-cell`: the live name
over the address, or the pseudonym over "Erased ‹day›"), Corrections recorded's Record. Every text cell carries
`data-label`, the badge's cell included; the actions cell none, its button named for its row. Your requests' Answer
(`.answer-cell`) wraps a long note inside its cell. The queue's Request id is a `.request-id` cell (monospace, broken only
where it must be); the Administrator's queue adds Institution ("None" for a request with none). Captions do not repeat the
heading and carry the filter's tail ("Kgosi Kgari Teaching Hospital's data rights requests, newest first: Erasure, Submitted"; "Every institution's" for
the Administrator). The pager
is drawn only past the smallest page size (`PagerControls.Drawn`, § Pager; T390), "Requests per page".

**A row's line** (flow 03's note row, generalised, T366, S4, S9). A row that needs a sentence under it (the activity
page's history note, the register's revoked and superseded STARs) is `tr.has-note`, followed by a row whose one cell
spans every column, `td.history-note`: the two share the row's edge, and stacked at 900px the line joins its row's block
and wraps, never cut. The register's lines: "Revoked 2026-10-13 at 09:12 SAST by Refilwe Mokoena: {reason}" and
"Superseded by STAR #18, issued 2026-10-13." (no supersession date is stored, so the successor's own).

**The STAR register** (`/admin/entrustment-decisions`, T366, flow 09; boards R3-6):
- The FilterBar pattern, a `search-container` form: Trainee (binds on change), Status (All, Active, Expired, Revoked,
  Superseded), applied with **Show**, and Clear filters once a filter is applied (F9). Nothing issued at all is the
  empty card "No STARs issued yet", with no form; filtered to nothing keeps the count ("· 0 shown") over "No STAR matches
  these filters." and what was asked; the card offers no second Clear filters, the filter bar's just above being the one
  (D10).
- Captioned "Issued STARs (entrustment decisions) · 5 shown"; the trainee is the row header; newest issued first, then
  STAR number descending. Issued's "review #2" is a link named "Open review #2" only where the reader may open that
  review (`EntrustmentDecisionDto.IssuingReviewReadable`, the review read ladder), plain text otherwise (S7), a 24px
  inline target, 44px at 390 (M9).
- Download on every row, Revoke (an outline button) on an Active one, each named for its row (T239). Revoke opens the
  page's one `ConfirmDialog` with its reason box (§ Button system, "A dialog with a field"); done, "Anele Dlamini's
  PAED-002 STAR is revoked." above the table, claiming no delivery of the mail (S6).

**One action per row** (T364, flow 08; round 2's C3). A row offers the one thing to do next, never two that compete:
Decisions due's held row offers "Open review #n" and no Schedule, a row that can be scheduled offers only Schedule. A row
with nothing to do says why in its status cell.

**Committee reviews** (`/committee/reviews`, T364, flow 08; round 3's R2-5):
- Seven columns: Trainee (the row header, a name or an erased trainee's pseudonym as stored), Panel, Period, Type, State,
  Decision, and the row's Open. **No Mode column** (C8): a check-in says so in Type, "Formative check-in"
  (`CommitteeDecisionWording.ReviewTypeShortLabel`).
- Period reads "2026 S2" with its evidence window under it (`.period-window`, each ISO date unbroken).
- State is the review page's badge (`ReviewSitting.StateBadge`): Scheduled is the one grey badge here and on Decisions due
  (S7). A check-in's Decision is "—", read as "None" (`aria-hidden` dash, `.visually-hidden` word); a withdrawn review
  says it was withdrawn, formative or not (T258).
- Captioned "Committee reviews at {institution}, newest scheduled first" (the institution only when every row is at one).
  No rule line above it: F6's semester-2 line went with T429 (semester 2 ends on 31 December, the College's own end).
- **Stacked at 900px and below** (`.clinic-table--stack .clinic-table--stack-wide`, M8), as Decision panels and By EPA
  are, each row a block whose cells name their column (`data-label`); its Open 44px there.
- The header's "Schedule a review" is a link to the schedule page, the page's own words (S7), for the five schedulers,
  once their access is read (C11).

A table **grouped by one column** puts each group in its own `<tbody>`, and the group's first row opens with
`<th scope="rowgroup" rowspan="n">` naming it; `app.css` aligns that label to the top of its group. No new class. The
committee review's evidence snapshot is one table per EPA, grouped by instrument (T167). A card that holds such a table
is an `article.detail-card--compact` whose `<h4>` it names with `aria-labelledby`. A line whose type declares no
instrument is grouped by its type, never by its name (T428; `EvidenceSnapshotGroups`, the type's id frozen on the line):
two such types sharing a name are two runs of rows, not one interleaved by date, and one called as a College instrument
is not merged into it. Groups sort by heading A–Z: the instrument's name, or the type's, where another type in the
snapshot (or an instrument in it) shares it, with whose it is by the portfolio's rule (`ActivityTypeHeadings`, T423),
"Reflection, set by the platform". The table prints no group heading; where a type's name clashes, the line's item
label (in the table and in the evidence picker) is that heading in place of the name, "Reflection, set by the platform
#12" (`CommitteeEvidenceDto.ItemLabel`); a unique name reads as before. The owner's words are read with the page, not
frozen. Before the EPAs, the registrar's **self-assessment and learning plan** has a slot of its own (T170; page 8's
fourth source for every EPA's decision): an h3 (`.snapshot-group-heading`, `#evidence-self-assessment`), a muted line,
then the one the panel reads (`SelfAssessmentEvidence.Latest`: the newest signed off, else the newest) as a list line,
"‹item link› · Mentor: ‹name› · ‹summary›" (the form's own label for who signs it off, else "Signed off by ‹name›"), and
under "Also in this window:" the others; or "None is dated within this review's window." Found by the instrument key `self_assessment`, never by a type. It is never also listed under
"Not about a single EPA", and the evidence picker still offers it. In the portfolio, section 2's card for that review
gains a "Self-assessment" field naming the one read, only where one was frozen, so no other file changes. No new class.

**Users' table** (2026-10-23, T376, flow 12, lane U; S1, S2, S20): one scope per person, in its own column (Users) or the
user page's who line, never a scope per role (Q4); exempt are Home's People card and flow 11's forms, which name a role's
invitation scope. The scope's words are `PersonScopeWords` (the institution's name for an Institutional admin, the
College's for a College admin, "—" with no institution, else "Paediatrics / Paediatrics" or "Any speciality"). Roles are
one a line (`ul.role-cell`), labels never keys, in the roles' one order (`WombatRoleLabels.InOrder`). A person with no role
reads "No role" (`.no-role-cell`) and, for an ended trainee profile only, "A completed or withdrawn registrar keeps an
account and its records." as its `.field-help`. Locked out is the administrative lock only, the badge with the lock icon
(`.badge.badge-declined.status-locked`). The row header is the name over the address (`.person-cell`), the address
breaking after its @ (`<wbr>`) with no `.col-wrap` on the header, and `overflow-wrap: break-word` on the address, so the
column never shrinks to split a word between 901 and 1100px. Institution and Scope are `.col-wrap` on their headers too,
with a 7rem floor (`.people-page .clinic-table th.col-wrap`, T376 build review P2), so "Paediatrics / Paediatrics" and a
hospital's name break between words, never inside one. A group's id on SSO mappings breaks anywhere (`.group-id`, P3): it
has no word to keep. A stacked table carries `role=table`, `rowgroup`, `row`,
`columnheader`, `rowheader` and `cell`, as `DataTable`'s `StackWide` emits.

**Completed and closed** (Trainees' third section, 2026-10-27, T379, flow 13, S11, S22, S24, F7; boards C01–C07): every
ended programme in the caller's scope, read on its own (`ListEndedProfilesQuery`, paged in SQL), the latest end first,
its count beside the h2 ("2 ended"). `StackWide`, inside `.closed-list`, captioned "Programmes that have ended, the latest
end first. An ended record is read-only." (never its heading again). Name is the row's header, with no `.col-wrap` ("Name
and institution" for the Administrator, the institution under the name in `.person-cell`; the address under it where two
share a name, C05). Curriculum and sub-speciality and Programme are `.person-cell`s (the curriculum over the
sub-speciality; "2023-01-15 to 2026-10-26" over "Training year 4 when it ended"), Programme `.col-wrap` on the
onboarding column's 7.5rem floor. Outcome (`.outcome-cell`) is the badge, Completed green or Withdrawn grey, then the day,
which never breaks. One View a row, "View Lerato Molefe's record", to the profile. `PagerControls` only past 20 ("Ended
programmes per page"), the focus on the section's h2 after a turn. None ended: "No programme has ended yet." An erased
person is listed under the pseudonym.

## Form system

(T342, flow 03: the activity form and Log an activity are § "The activity form" at the end of this section; the rest
holds for every form.)

```css
.form-container   /* surface card with padding, border, shadow */
.form-grid        /* grid-template-columns: repeat(auto-fit, minmax(min(250px, 100%), 1fr)); gap 1.5rem */
.form-grid--wide  /* minmax(min(350px, 100%), 1fr) — wide sections that must not truncate */
.form-group       /* flex-column, gap .5rem, label on top of input; a field-level fieldset too (T188) */
.form-group > p   /* no margin: the group's gap spaces a group's help and status lines (T188) */
.form-group > .btn /* keeps its own width in the column: Add year (T188) */
dl.form-group     /* no margin on it or its <dd>s: a field shown as text to a caller who may not change it (T302) */
.full-width       /* grid-column: 1 / -1 */

.form-control     /* 38px: min-height 2.375rem, padding .375rem .75rem, border --input-border, radius --radius-md (T335) */
.form-select      /* native <select> styled with a chevron data-URI */
.form-select-sm   /* compact variant */
.form-control.invalid, .form-select.invalid, textarea.invalid, …[aria-invalid="true"]
                  /* an invalid control: --danger-color border + a 5px left stripe (T236, T335; with .input-validation-error) */

.form-actions     /* flex, justify-end, gap .75rem, padded-top, top border */
.scale-choices    /* one radio per line for a rating scale's points, lowest first (T205) */
.workflow-action-reasons /* list under a workflow action row: why a disabled action cannot be taken (T107) */
.stage-minima     /* grid: training year | rung picker (up to 18rem, floor 0, T266) | Remove, one row per year (T125) */

/* The activity form and Log an activity (T342, flow 03), in app.css under "Flow 03: Log an activity and the form (T342)" */
.form-column      /* Log an activity's column: max 52rem, its blocks 24px apart (notice, summary, form, check line, bar) */
.activity-form    /* ActivityForm's root: its sections 24px apart */
.form-section     /* a section: a .detail-card one deep, named by its h2 (-head: h2 + .form-section-owner) */
.form-section--locked /* someone else's section, not filled in yet: dashed --input-border frame on the page's ground */
.form-section-lockhead /* its head row on --header-bg: h2, then the lock icon and the owner line */
.form-section-lockbody /* its body: a pending rung row, then .form-section-empty ("Not filled in yet.") */
.field-help       /* a field's help under its control, muted 0.9rem */
.field-readback   /* the chosen option of an EPA or person select, printed in full under it (T323) */
.required-mark    /* the visible * of a required field, --danger-color, aria-hidden */
.form-readout-value /* a read-out value keeps its lines (pre-line) */
.rung-row, .rung, .rung--pending, .rung.is-chosen, .rung-check, .rung-descriptor /* the read-only ladder (RungRow) */
.refusal-summary-list /* the refusal summary's lines, each a link to its field's input */
.submit-check     /* the check line above a form's moves: body text on --info-bg, a --secondary-color stripe */
.form-actions--moves /* the action bar of a form with workflow moves: the move first, no top rule; stacks below 641px */
.btn-quiet        /* words on no ground, underlined, --link-color ("Keep the request"); --danger for Cancel, pushed last */
.btn.is-unavailable /* a move the actor cannot complete from here: aria-disabled, never disabled (T107, A10) */
.btn[aria-disabled="true"].is-running /* the move running: keeps the focus (T234, C10) */
.move-reasons     /* under the bar: why each unavailable move cannot be made, named by its button's aria-describedby */
.instrument-group, .instrument-group-head, .instrument-picker, .instrument-link /* the instrument picker (Q1) */

/* The rater's form (T350, flow 04), in app.css under "Flow 04: the rung picker and the request fold (T350)" */
.rung-picker      /* the rated level field's fieldset.form-group (RatedLevelPicker): min-width 0, so six cells fit at 390 */
.rung-choice      /* a rung cell round its native radio: 3.5rem, accent-color, filled when .is-chosen, ring on :focus-within */
.rung-legend, .rung-legend-marker, .rung-legend-list /* "What each rung means": a details, its chevron, the descriptors */
.section-fold, .section-fold-head, .section-fold-show, .section-fold-owner, .section-fold-body /* the request fold */
```

**Rules:**

- Every form is inside a `.form-container`, except an activity form, whose sections are each a card of their own
  (below). Every form's submit/cancel cluster is a `.form-actions` row at the bottom.
- **An auto-fit grid's column asks for its width or the whole container, whichever is less**: `minmax(min(350px,
  100%), 1fr)`, never a bare `minmax(350px, 1fr)` (T226). A bare one is 350px in a container with less room: the scale
  editor's Name input stuck out of its card at 390px, and out of the one-third column of `.details-grid` at every width
  that has two columns, and the EPA page's fields ran 48px past its form's card at 641px. The same holds for
  `.search-grid`, `.check-grid` and `.dashboard-grid`; `Design/NarrowLayoutTests` scans app.css for any other.
- `<FormField>` wraps a `<label for="…">` + input slot + `.validation-message` target. Its help text carries the id
  `FieldHelp.Id(InputId)` (`{InputId}-help`). The input in the slot is the caller's markup, which a component cannot
  change, so **a caller that gives a field `HelpText` names it on the input**:
  `aria-describedby="@FieldHelp.DescribedBy("x", helpText)"`, or `@FieldHelp.Id("x")` when the help is constant.
  `DescribedBy` lists the help first, then any other region that describes the input (a warning, a refusal), and is
  null when there is nothing, so the attribute is left off. `FieldHelp` is its own class because every page also imports
  the schema's `FormField`. A literal id passed to it is the field's own `InputId`. `FieldHelp.Id` keeps only
  characters an id list can carry (`FieldHelp.IdPart`), because an activity form's input id is a free-text field key;
  build any other id that is named in an id list from a key the same way. `FormFieldHelpTextLinkTests` scans every
  caller (T193; T205 did the MSF comment boxes).
- **Help goes in `HelpText`, never into the slot.** A bare `<small class="muted">` or `<p class="form-hint">` under the
  input is read by no screen reader. A line that does belong in the slot (the curriculum editor's "Suggested because …")
  has an id, and the control names it after its help. A group's help (a `<fieldset>` of checkboxes or rows) has an id
  the fieldset names. The same scan fails on help written into a slot (T193).
- Inputs default to `.form-control`. Selects use `.form-select` (never native unstyled).
- **An option of a `<select multiple>` rendered from data is keyed by what it offers**: `<option @key="candidate.UserId"
  value="@candidate.UserId" selected="@isSelected">` (T257). Unkeyed, Blazor reuses the option elements by position when
  the list changes (the panel form's Members list left out the chair), and a browser ignores a change to the `selected`
  attribute of an option the user has clicked, so the element reused for the next person shows them selected when the
  form does not hold them, and the next click sends them. `Design/MultiSelectOptionKeyTests` scans every page. No page
  has a multi-select since flow 08 (T364): the rule stands for one a page adds.
- **The seat picker** (2026-10-13, T364, flow 08, Q5; round 3 S3, S6, S7): who sits on a decision panel is chosen by
  person, never in a multi-select. First the Chair select ("Choose a chair", then "Sarah Botha
  (botha@kgk.wombat.local)": the name and the whole address), with its help "Only active committee members at the panel's
  institution who are not trainees are listed." and the chair note (below). Then a group (`div.choice-group`,
  `role="group"`, `aria-label="Seats"`) holding a stacked `.clinic-table` captioned "Seats on the panel: the active
  committee members at Kgosi Kgari Teaching Hospital who are not trainees, by surname", one row a candidate, by surname:
  the row header is `.person-cell` (the name over the whole address, which wraps anywhere), and the cell a
  `fieldset.form-group.choice-row` keyed by the person (`@key`), its visually hidden legend "Seat for Sarah Botha", and
  three `.form-check` radios in a `.check-grid`: Not seated, Member, External member. The chair's row has no radios: a
  `.readonly-value` "Chair · chosen above". Under the table the count, `.field-help` (`#panel-seat-count`): "2 seats: the
  chair, 1 member and 0 external members." ("1 seat", "1 member", "1 external member"), and the externals' help. A panel
  refused for its seats (a panel of one) marks the group `.is-invalid` (the shared stripe, a border in forced colours, no
  padding shift), puts the refusal at the group's top as its `.validation-message` (`#panel-seats-msg`), which the group
  names with `aria-describedby`, and the summary's "Seats: …" line focuses the first radio. `Design/MultiSelectOptionKeyTests`
  holds each person's group keyed.
- **Required marks** (T373, flow 11, M11): a required field's label ends in the required mark (`span.required-mark`,
  `aria-hidden`), its control carries `aria-required="true"` (never the native `required`, which lets the browser refuse
  in its own words before the page can: T400, flow 18, S6, the institution's create page and record), and "* marks a field you must fill in." stands above the
  form's first field; a group's legend adds a visually hidden " required". No "(optional)": a field's help says what leaving
  it empty does ("Leave it at Any speciality for the whole institution."). A single possible value is read out as
  `dl.form-group` with `dd.readonly-value` (S18). **On Invite a person, a field the chosen role does not take is not drawn,
  never disabled** (S15); elsewhere the form system's disabled rules stand. Each refusal sits under its field
  (`.validation-message`), the control marked (`aria-invalid`, `.input-validation-error`) and described by it, the focus on
  it; a radio group's under its legend, the group `.choice-group.is-invalid`, the first radio focused; never a summary
  (Q3). Resend's `aria-disabled` and the old link Alert are gone with the OneTimeLink.
- Validation summaries render as `.validation-summary-errors` (red panel) at the top of the form. Per-field errors render as `.validation-message` under the field.
- **An invalid field shows it on the control**, not only in the message under it (T236). Blazor's inputs carry `.invalid`
  and `aria-invalid="true"` while the `EditContext` holds a message for them. A control a page marks by hand, where the
  page can tell the server will refuse what is typed (T192's encounter date, T125's rung picker, T205's MSF comment),
  carries `.input-validation-error` and `aria-invalid="true"`. On a `.form-control`, a `.form-select` or a `textarea`,
  `app.css` gives every one of them a `--danger-color` border and a 5px stripe down the left edge: the 1px border and a
  4px inset shadow, `inset 4px 0 0 var(--danger-color)` (the round-3 token sheet's; 3px until 2026-09-27, T335, flow
  01). The stripe is the cue that is not colour (WCAG 1.4.1); a shadow, not a wider border, so the text does
  not move as a field turns invalid while it is typed in. In a contrast theme (`@media (forced-colors: active)`), which
  drops shadows and paints every border one colour, the stripe is a 5px left border instead. The rule comes after
  `.form-control` and `.form-select`, which are as specific as `.input-validation-error`. A checkbox or radio is not
  marked, since a native one takes no border; its message says it. There is no field CSS class provider: Blazor's own
  class names are the ones styled, so a page marks a field by giving it a validation message, and a hand-made control by
  the two markers above, never by a style of its own. `Design/InvalidFieldStyleTests` pins the rule, and its
  `ShowsInvalid(element)` matches a rendered control against the rule's own selectors, which a page test uses to show a
  refused field is one the rule styles (the activity form's encounter date; the committee review's staging and decision
  forms mark theirs with `aria-invalid`, T361).
- **A field the server refused is marked, not only named** (T263). An activity form's refusal names each field by its
  label in words, and carries the fields' schema keys beside the message (`ActivityFieldsRefusedException.FieldKeys`;
  CUSTOMIZATION.md § Keys are for logic). The page hands them to `ActivityForm` as `RefusedFieldKeys`, the refusal's
  words as `RefusalMessage` (T342), and the id of the summary or alert that shows it as `RefusalId`. Each control named
  takes the two markers above, shows its own part of the refusal under it (`.validation-message`, id `<key>-msg`; the
  words cut one field a line by `FieldRefusals.Split`), and names in its `aria-describedby` its help, its message, any
  notice, then the summary (`FieldHelp.DescribedBy`). A multi-choice group's fieldset names the summary, and its
  checkboxes are not marked. A field the actor may not write has no control (below), so a refusal that names it is said
  under its read-out value, so the actor sees which field stopped the move. **A changed value drops its marks and its
  message at once**, and the form's hints come back (T342, Spec § 3); the summary stays until the page's next action.
  The places are `/activities/new`'s refused create (`NewActivity.RefusalAlertId`, the `RefusalSummary` with id
  `refusal-summary`), a refused move on the activity's page (`ActivityView.ActionRefusalAlertId`) and the notice of a
  submit refused straight after the create (`ActivityView.NoticeAlertId`, the keys riding on
  `ActivityNotice.RefusedFieldKeys` and the words on `ActivityNotice.Refusal`). `Activities/RefusedFieldMarkingTests`
  holds them.
- Multi-step forms get `<fieldset>` with a styled `<legend>` — both reset in the CSS.
- Checkbox: `<div class="form-check">` wrapping a `.form-check-input` + `<label>`.
- A group of checkboxes is a `<fieldset>` with a `<legend>`, the checkboxes inside a `.check-grid` (columns of
  `.form-check`), every checkbox with its own unique id. **Not** a `<FormField>`: its `<label for>` would point at
  no single input. When two groups share a page, prefix their ids differently (`edit-tool-{key}` / `add-tool-{key}`,
  as T122's curriculum tool list did while the edit row and the Add form shared the items page, before T392).
- **A fieldset that is one field is a `fieldset.form-group`, wherever it is** (T177 in `ActivityForm`, every page since
  T188): a group of checkboxes or radios, and a field with no control to name (the activity form's file placeholder,
  an unsupported type). `.form-group` makes its legend read as that field's label, like the labels beside it, not as a
  section title. It sits straight in the `.form-grid` among the `<FormField>`s, `full-width` when its options need the
  row, never inside a wrapper: the MSF campaign form's EPAs (T147), the curriculum item forms' Minimum by training year
  (`StageMinimaEditor`, whose own fieldset is the grid item, T125) and Tools (T122), the committee review's Evidence it
  rests on (T131) and Present (T165), the activity form's multi-choice, and the MSF questionnaire's scale (T205). A
  required group carries the mark a required `<FormField>` does, in its legend (`*` hidden from a screen reader, then
  a visually hidden "required"). Help text goes inside the fieldset, which names it with `aria-describedby`, and is a
  `.page-subtitle`, the size of a `<FormField>`'s help: a `<p class="page-subtitle">` under the legend, or the activity
  form's `<small class="page-subtitle">` after the options. A status line in the group ("Select a trainee first.") is
  one too; a `.field-warning` stays a warning. The group's gap spaces its parts, so a paragraph in it takes no margin,
  and a button in it keeps its own width. A group inside such a field (the evidence picker's lines by EPA) is a form
  group too, and is set in by a 2px rule down its left, because its legend is the same size as the field's. Its legend
  is floated, so it is laid out inside the group and the rule runs its full height (a rendered legend straddles the
  top border, and the rule began halfway down it); a floated legend still names its fieldset. A fieldset that
  **holds** fields (a `.form-grid` or `<FormField>`s; the curriculum item's edit row was one until T392) is a cluster, and
  keeps the section-size legend; an activity form's section is a `<section>` since T342 (below). `Design/FieldGroupTests`
  reads every `<fieldset` in every `.razor` file, the render fragments in `@code` included, and fails on a field whose
  class does not write `form-group` out (one an expression adds is sometimes not there), and on a paragraph in a field
  that does not write `page-subtitle` (or `field-warning`, or the group's own refusal, `validation-message`) out.
- An option is shown by its label, never by the key it stores (T191): `<option value="picu">PICU</option>`, and a
  checkbox's id is built from the key, checking it stores the key, and its `<label>` shows the words. A schema option
  is a bare string only when the string reads as words ("1"); a key is written
  `{ "value": "admission_notes", "label": "Admission notes" }`, and the builder's Options box takes it as
  `admission_notes | Admission notes`. The box holds one option per line, and a comma is part of the option, never a
  separator. The portfolio export prints the label too, except on a scale, where the rung the College prints comes
  first (T100). A field that stores an id prints as what the id names, never as the id (T199,
  `PortfolioFieldReferences`): an `epa` field as its picker labels it ("PAED-003 — Title", "(no longer in use)" after
  one not in force), a `user` field as the person's name (never their address; "Unknown person" when the account is
  gone), and a campaign's evidence record's `campaign_id` as the MSF section of the same export heads that campaign,
  "Annual MSF (Campaign #3)".
- A rating scale answered by choosing one point is a `fieldset.form-group` whose `<legend>` is the question (with the
  required `*`), holding a `.scale-choices` list of `.form-check` rows: one radio each, lowest point first, each with its
  own id and `<label for>`, a point's description as a `<small>` in its label (T205, the MSF questionnaire). A list, not
  a `<select>`: every point's label stays in view. Not a `.check-grid`: an ordered scale reads down, not in columns.
- **A password is a `PasswordField`** (`Components/Shared/PasswordField.razor`; 2026-09-28, T339, flow 02; R3-SI-Toggle;
  the round-2 review's A3–A5, B6, B7, E9): its label, its input and its Show toggle, in a `.form-group`, then whatever
  the page gives it (a `.validation-message`, `PasswordRules`). The toggle (`.password-toggle`) is a `.btn.btn-outline`
  8px to the right of the input in `.password-field`, never inside it, as tall as the field (38px; 44px below 641px),
  with the `eye` icon and the word "Show". Its name is "Show" and the field's label lower-cased, exactly ("Show confirm
  new password", C5); it carries `aria-controls` (the input) and `aria-pressed`. Pressed, it keeps the word "Show" (E9):
  the `--secondary-color` fill with `--on-fill` words (4.86:1) and the `eye-off` icon say it is on; the stylesheet swaps
  the icon from `aria-pressed`. **On a page with no circuit** (`RendererInfo.IsInteractive` false: every signed-out page,
  change password, and an interactive page's prerender) it is rendered `hidden` with `data-password-toggle`, and
  `wombat.js` drives it: one delegated click listener; the toggles shown as the page loads and after an enhanced
  navigation; every controlled field back to `type="password"` (and `aria-pressed="false"`) as its form is posted and
  when the page comes back from the back-forward cache. No inline handler (the CSP). With script blocked there is a
  plain password field and no dead button: `[hidden] { display: none !important }`, since `.btn`'s `inline-flex` beat the
  browser's own `[hidden]`. **In a circuit** it toggles through `@onclick` (My account's Remove dialog, the
  administrator's reset card); `Value`/`ValueChanged` bind it on input, and a field nothing binds takes no input handler,
so a password typed in a circuit does not cross it keystroke by keystroke. It replaced `PasswordToggleButton`, a 28px word
  inside the field's end that toggled over JS interop from a circuit, so it never worked on a static page (T181).
  `Design/PasswordFieldTests` and the shared assertion `TestSupport/PasswordToggleMarkup` hold every page's toggle.
- **A new password lists the six rules under its field before anything is typed** (`PasswordRules`, `.password-rules`,
  muted, 5.09:1; C2, E11), which the field names with `aria-describedby` until a refusal is shown (§ Account / auth page).
- **A field the caller may read but not change is text, not a control** (T302). Where the command behind a field
  refuses the caller, the form does not offer its control (§ Table system, T211: read from the policy the command's
  rule is, with `IAuthorizationService`). The field stays in the grid as a `dl.form-group`: its `<dt>` where a label
  stands, the stored value in a `<dd>`, and a `.muted .text-sm` `<dd>` saying who sets it ("Set by a global
  administrator."). The institution page shows an InstitutionalAdmin its Status so; an Administrator gets the Active box,
  and Deactivate behind a `ConfirmDialog` (§ Button system).
- A workflow action the actor may take but cannot complete (T107) is a **disabled** button, never a hidden one. Its
  reason is visible text in a `.workflow-action-reasons` list below the row, starting with the action's name, and the
  button points at it with `aria-describedby`. A tooltip alone is not enough.
- An action that can be taken but has a consequence worth knowing first (Start review while MSF campaigns from the
  window are unreleased, T173) says so in a `<span class="muted">` beside the button in its `.form-actions` row, and
  the button points at it with `aria-describedby`. Say it at the button even when a notice elsewhere on the page says
  it too: on a narrow screen the notice can be several cards away.

- **A choice of one among a few kinds, each needing a sentence, is radios, not a select** (T364, flow 08; round 3 S1,
  S6): the schedule page's Review type is a `fieldset.form-group` holding a `.scale-choices` list of
  `.form-check.review-type-choice` rows, each a native radio named by its label, the kind alone ("Pre-graduation review"),
  with its help under the label as a `small.page-subtitle.review-type-help` (`{id}-help`) that the radio names with
  `aria-describedby`, so the name stays short and the help is read as its description (T364, build review D7).
  **The whole row chooses the radio** (T375): the row is `position: relative` and its label's `::after` covers it, so a
  tap on the help line, or anywhere in a 44px row below the label, lands on the label; the name and description are
  unchanged. Invite a person's Role radios use the same rows.
  **Preselected**: the choice the command takes when none is asked for is checked as the page opens
  (`CommitteeReviewTypes.DefaultFor`, F4), so the form never refuses a missing type. A kind chosen by hand is kept while a
  change of panel or period still offers it; one never chosen follows the default for the new panel and period (D4). A flag that changes the kind (the
  old "Formative only" tick) folds into the radios as one more kind (Formative check-in, T309 item 3).
- **Dates are typed in the browser's date input** (`InputDate`, F3) and every date shown is ISO (`2026-10-12`). No text
  field asks for an ISO date, and none refuses its format: the browser's input cannot send one that does not parse.
- **A refused field the page checks itself is marked through the EditContext** (T364, C7, T324): the page adds its message
  to a `ValidationMessageStore`, so Blazor's own `.invalid` and `aria-invalid` mark the control and app.css's rule styles
  it; its message is a `.validation-message` under it (`{id}-msg`), which the control names, then the summary. A radio
  group takes no mark: its message is named by the fieldset. No refusal points at a disabled control.
- **A value that follows from another field is an `<output>`, not a field** (T373, flow 11, S18; T306): Admit's Training
  year is `<output for="admit-start" class="ty-output" aria-live="polite">` under a real `<label>` "Training year", reading
  "Training year 4" or "Not started: the programme starts on 2027-01-15", its help "Training years turn every 365 days
  from the programme start, counted to ‹today›. It follows the date when you change it." The page asks the Application
  for it (`GetAdmissionDatesQuery`) each time the start changes; Razor never counts the blocks itself.
- **A date left empty says what it will be** (T373, M03, F4, check rule 7): Expected completion's help is "Leave this
  empty to derive it from the curriculum window." and, while empty, "Left empty, it will be 2027-01-15." When the date it
  would be derived as has passed, the help is the refusal's one sentence, "Left empty, it would be 2024-01-15, which has
  passed. Enter the expected completion."; once Admit is refused, that sentence moves to the field's
  `.validation-message` (`admit-end-error`), the field is `aria-invalid` and described by both, the help goes back to its
  first words and the focus goes to the field: the sentence is shown once. A start more than four years back is a
  `.field-warning` under Programme start, which names it (M07): a warning, never a refusal.

- **The builder's refusals** (T398, flow 17, Q6). A refused save is a `RefusalSummary` at the top of the result region,
  "Nothing was saved." and "Everything you typed is kept.", one line a place prefixed by the page from the place
  ("Details:", "Form:", "Form, section ‹title›:", "Workflow, move ‹label›:", "Workflow:", "Credit:"), each a link whose
  press (`LineAction`) switches the tab, opens the row's editor in place and focuses its key, its control (flow 21's
  places, below) or Details' control; the words again at the place (`p.validation-message`, the control `aria-invalid`, the words first in its
  `aria-describedby`); each tab's count in its name. The builder tells a refusal from a failure itself (P1): anything that
  is not a refusal is the fixed sentence, logged. The stripes of an open or a refused row keep a 4px edge in a contrast
  theme (Highlight, CanvasText; S28).
  **Flow 21's places** (F2, T13, S19, S35): the prefixes add "Form, field ‹label›:", "Workflow, state ‹label›:",
  "Workflow, state in row ‹n›:" / "Workflow, move in row ‹n›:" (a blank key), "Credit, rule ‹n›:" ("Credit:" stays for
  JSON that does not parse). A line opens the editor first, then focuses its target: a condition's Field, Test or Value,
  or a kept rule's JSON box (`kj-‹owner›-json`); a move's From, To, Who moves it or a Fields required box; a state's Edit
  (an unreachable state) or its Key; the start select; a rule's Counts or Level from, or its Edit with the editor closed
  (the rule's EPA field), or a kept card; Details' This tool is or Name. A place the editor does not show opens Edit as
  JSON and focuses the textarea. The same words stand at the control and on the row or card (once, at the control while
  the editor shows it): a workflow row's in a data cell (a state's Who cell, a move's Fields required cell), never its
  `th`, describing the row's Edit and Delete; the row or card striped (`tr.is-refused`, `.detail-card.is-refused`, a
  field row's `.is-refused` for a refused condition). The page refuses before sending what it can see: a condition row
  with no field, a value test with no value, a number test whose value is no number, a Who that does not read, a Counts
  that is no whole number, a key with other characters, a state a move or the start names that is no longer declared
  (T427). Domain sentences name no owner (the prefix does): "Its condition
  names 'audience', which is not a field of this form."
- **A condition** is a `fieldset.condition-row`, its legend "Condition ‹n›", a hairline between rows (R2); its controls
  are a `.form-grid`, one control a line in the editor's width (Test and Value share a line only from about 361px of
  it). The part's lines (the read, the kept-rows line, Section's sentences, Move's reason) are `p.page-subtitle`, a
  field's help size (T188).

### The activity form (T342, flow 03)

`ActivityForm` (`Components/Shared/Activities/`) renders an activity type's schema for filing (Log an activity), for the
activity's page, and for the builder's live preview, in the schema's own order (E6: the College's seeds are never
reordered). Log an activity is `NewActivity.razor`. Drawn in `design/flows/03-trainee-files-activity/round-3/`
(R3-C-Log, R3-C-Activity, R3-Spec).

- **Sections one card deep.** Each schema section is a `<section class="detail-card form-section">` named by its `<h2>`
  (`aria-labelledby`, id `sec-<key>`), never a fieldset and never a card inside a card. What it is depends on the reader:
  - **Open**: the reader may write at least one of its fields. Its fields are a `.form-grid` of `.form-group`s. A field
    the reader may not write, among ones they may, is text, not a disabled control: a `dl.form-group` (T302).
  - **Filled**: they may write none of it, and it holds a value. It is read out as a `.details-list--stacked` (a
    field's label over its value, in words: an option's label, a person's name, an EPA's "Code — Title"). The page may
    give its head a line, "Filled in by David Naidoo, 2026-09-29" (`SectionAttributions`).
  - **Locked**: they may write none of it, and it holds nothing yet. `.form-section--locked` (C14): a head row on
    `--header-bg` (the lock icon, the title, the owner line) over a body on the page's ground, in a dashed
    `--input-border` frame; no inputs. The owner line comes from the section's own `editable_by` (`subject|creator` when
    unset, as `FieldPermissionEvaluator` reads it; the build review's G2):
    - a `field:` owner is the person that field names: "Fatima Khumalo fills this in" (`LockedOwnerName` for the page's
      hand-off field, else the field's own option), and while nobody on the list is named, the field by its label, "The
      assessor you name fills this in";
    - a `role:` owner is the role by its label, since nobody is named: "A coordinator fills this in" (`msf_cpsa`'s and
      `learner_feedback_cpsa`'s review);
    - the author's own section (a submitted `qi_project`'s empty PDSA cycles) has no owner line, and reads "Not filled
      in.": nobody else is to fill it in, and its author no longer can.
    On a closed record (`LockedSectionsClosed`) the line says who was to: "Fatima Khumalo was to fill this in.", "The
    assessor was to fill this in.", "A coordinator was to fill this in.". Its body is the pending rung row of a scale field
    it holds, then "Not filled in yet." ("Not filled in." when finished, or the author's; on a record closed at a dead end
    it says why, "Not filled in: it was declined.", "Not filled in: it was cancelled before it was submitted.", T347). It is not `.detail-card--empty`,
    which is centred and muted and has no head.
  - An open section says "You fill this in" in its head when the form has another kind beside it.
- **The input's id is the key with `-in`** (`ActivityFieldIds.Input`, built through `FieldHelp.IdPart`): a summary's link
  lands on the control. A multi-choice or file group's fieldset carries it, and so do a read-out's row, a locked field's
  `dl` among writable ones and a locked section's refusal line; each of those has `tabindex="-1"`, so the link can give
  it the focus (the build review's A2; § Alerts, "The refusal summary").
- **Section headings** are `h2` under the page's h1; the builder's live preview, under its own `h3`, passes
  `SectionHeadingLevel="4"` (G8).
- **The required mark.** The label ends in `<span class="required-mark" aria-hidden="true"> *</span>`, and the control
  carries `aria-required="true"`. One line above the first section explains it: "* marks a field you must fill in."
  (A15). A required group keeps its legend's visually hidden "required". The MSF forms carry it too (T369, M7): New MSF
  campaign on every field F6 names (Template, Trainee, Opens on, Closes on, the three minimums, the EPA legend, the fold's
  three fields) and the campaign page's add form on the address and a learner's teaching context; never on a select that
  always holds a value (the respondent group). They draw their fields by hand, not with `<FormField>`, whose mark is the
  older one.
- **A counter is a second `.field-help`** (T366, flow 09, S9): "153 of 4,000 characters" under the help, named after it
  in the control's `aria-describedby` (`appeal-reason-help appeal-reason-count`, then the refusal's id when refused). It
  counts in the browser as the person types (`js/review-appeal.js`), so no keystroke costs a round trip, and the page
  renders the same words from what it holds. The control carries no `maxlength`, which would cut a paste silently: the
  counter shows the excess, and the action refuses it under the field. The lodge block's reason (4,000), the
  register's revocation reason (1,000, "Give the reason in 1,000 characters or fewer.", D2) and the MSF report's
  narrative (4,000, "106 of 4,000 characters"; "Write the narrative in 4,000 characters or fewer.", T369) all count this
  way, and so do the data-rights pages' reason and decision note (4,000; "Give your reason in 4,000 characters or
  fewer.", "Give your note in 4,000 characters or fewer.", T387, S24, review P4).
- **The refusal first in `aria-describedby`** (2026-10-30, T387, flow 14, N17): on the data-rights pages a refused field
  names its refusal, then its help, then its counter (`dr-reason-msg dr-reason-count`; `decision-note-err
  decision-note-help decision-note-count`), so the refusal is read before what the field is for. The earlier flows' order
  (help, counter, then the refusal) stands where it is built; a new form takes N17's. A refusal goes once its field
  changes, and a refused radio group's radios are `aria-invalid` as well as its fieldset `.is-invalid` (review P6).
- **Help under the control**, `p.field-help` with id `<key>-help`, named first in the control's `aria-describedby`. An EPA
  or person select prints its chosen option in full under it (`.field-readback`, `aria-hidden`: the select already says
  it), so nothing is cut off at 390px (T323). The EPA picker stays a native `<select>` with each option's full text.
- **A choice of sentences is radios, not a select** (T366, flow 09, T323): an option that is a sentence ("Remitted: the
  appeal body replaces the decision") is cut by a closed select at 390px (measured: 322px of text in 262px), so the
  appeal's Outcome is two radios in flow 08's `.choice-group` (`.is-invalid` when refused, the first radio taking the
  focus), one a line (`.check-grid.resolve-outcomes`), neither chosen at first (T307). The resolve form is one column at
  read width (`.resolve-form`, 48rem).
- **The rung row** (`RungRow`): where the reader cannot write a scale field, its value is an `<ol class="rung-row">`, every
  rung of the ladder abreast, the chosen one filled (`--secondary-color`, `--on-fill`) and named in words ("4, chosen"),
  its descriptor under the row (`.rung-descriptor`). Before the section is filled the rungs are pending: dashed, and
  `aria-hidden`, the list named "Entrustment level: 1, 2, 3a, 3b, 4, 5" (A12). The value stored is the rung's Order (5 is
  "4").
- **The rung picker** (`RatedLevelPicker`; T350, flow 04, R4; round 2, E3 and C7). The writer of the rated level field
  (the schema's `rated_level_field`) chooses on the rung row: radios, as wide as its ladder, the descriptors under "What
  each rung means". Any other scale field, or a ladder that fails to load, keeps the select; the builder's preview and
  Log an activity pass no ladder, so they keep it too. It is a `fieldset.form-group.rung-picker` whose legend is the
  field's label (with the visually hidden "required": a group cannot carry `aria-required`), the College's help under
  it, then one `label.rung.rung-choice` round one native radio per rung (`name` the field's key, `value` the rung's
  Order), `is-chosen` and `checked` as conditions on them, each `li` keyed by its rung's Order (`@key`) so a press, one
  round trip through the form's update, patches the radio the keyboard is on. The browser's radio group does the keys:
  arrows move and choose, Tab leaves the group, and with none chosen Tab lands on the first rung. The first radio
  carries the field's input id (`<key>-in`), so a refusal summary's link lands on the field; the others `<key>-in-<Order>`.
  Each radio is described by its rung's descriptor, a `hidden` span `rung-desc-<Order>` outside both folds (T352, A6:
  hidden, not visually hidden, so browse mode reads each descriptor once, in the fold; `aria-describedby` reads it) (a rung
  with no descriptor names none), and while the field is refused by its message (`<key>-msg`) too; the refused group is
  `role="radiogroup"` with `aria-invalid`, which ARIA does not permit on a radio (T350 build review, A5); the "chosen" beside the filled rung is `aria-hidden` (the browser says "checked"). The
  chosen rung's descriptor is under the row (`.rung-descriptor`, as RungRow's). "What each rung means" is a
  `details.rung-legend` under that: with no rung chosen, open at 1280 and shut at 390 (two read-only renderings,
  `.only-wide` and `.only-narrow`, toggled by CSS at 641 px, never a script; neither carries an id); once one is chosen,
  one, shut. Its summary says Show while shut and Hide while open (`.fold-show` / `.fold-hide`).
  - **The rung cell:** each rung is a 3.5rem cell, a native radio above its 1.1rem label, at every width; the radio kept
    native with `accent-color` (`--secondary-color`; `--on-fill` on the chosen rung); its unchecked ring is the
    browser's (Chromium #767676, 4.54:1 on the surface), not a token. The focus ring is on the cell (`:focus-within`).
- **The request fold** (T350; round 1, E3; round 2, E2). While the reader has a section to fill, the activity page passes
  `FoldFilledSections`, and each filled read-only section is drawn twice: its card, `.only-wide`, and a
  `details.detail-card.form-section.section-fold.only-narrow`, shut, whose summary is the title, "Filled in by …"
  (`.section-fold-owner`) and Show / Hide (`.section-fold-show`), with no gist, and whose body (`.section-fold-body`) is
  the same read-outs. Every id in the fold is its card's with `-narrow` after it. A refusal naming one of a fold's fields
  opens it, and `wombat.focusById`, given an id whose element is not displayed, focuses its `-narrow` copy, opening that
  copy's fold first: so on a phone a refusal summary's link reaches the field (T350 build review, A4, G1). Every other
  reader keeps the sections as they are. The folds' summaries, like "What each rung means", are 44 px at every width.
  **The section's heading stays inside the summary** (T352, A8, decided): some screen reader and browser pairs flatten a
  summary's children, so on a phone a folded section may be missing from the heading list. Accepted: the summary is a
  disclosure in the tab order whose name is the section's title, who filled it in, and Show, and the sections it folds
  are the ones the reader is not filling; the heading the reader needs, their own section's, is a card's. Moving the
  heading out of the summary would put the title outside the control that opens it.
- **A person is read by name** (T350, note 15; round 1, E4): a read-out of a `user` field is "Fatima Khumalo", not the
  directory's "Fatima Khumalo (fatima@kgk)" (`NomineeNames.NameOfLabel`). The picker's options and the read-back under
  it keep the address, which tells two people apart while picking.
- **Hints.** Only a type whose credit rules can credit carries either (`EncounterDatePolicy.CanCredit`). The late-filing
  warning (`.field-warning`) sits in the date's always-present `role="status"` region (A3). A date before the programme
  started is a predicted refusal (C9): the field's own `.validation-message`, worded for its reader
  (`ProgrammeStartWording.Hint`, `ReaderIsSubject`: "your programme" / "the trainee's programme", C12), with
  `aria-invalid` and the invalid marks. Both show once a date is entered (the date input's change), or at once on a form
  that opens with one (File it again, a draft).
- **The action bar** (`.form-actions--moves`), one rule on Log an activity and the activity page (§ Page-level
  patterns, "Record page with a workflow", adds that page's other buttons): the move first and filled (`.btn-primary`),
  Save draft after it and outlined. A move's button is its own label (`WorkflowTransition.LabelFor`: "Submit", "Log",
  "Complete"), and adds " to <name>" only when the move hands the activity to the person a filled user field names
  (`MoveHandOff`; E4, C3; `FilingWords.MoveButtonLabel`): the name is the picker's own option for the value on the
  form, reported by `HandOffNameChanged`, so a nominee picked or changed names the button at once, saved or not. A
  pressed move keeps the focus, `aria-disabled="true"` and `.is-running` while it runs, and reads its -ing form
  (`FilingWords.Running`: "Submitting…", "Logging…", "Completing…"; for a label of more than one word the first word's
  -ing form with the rest kept, "Recording discussion…", "Signing off…", T350 note 2; a verb whose last consonant doubles
  is spelled from a table of the seeds' and the likely builder verbs, "Submitting…", "Referring…", "Admitting…", and one
  outside it takes the plain -ing, the T350 build review's D3; "Working…" only for a first word it cannot form; "Saving…"
  for Save draft), and a visually hidden status says "Submitting." ("Recording discussion.");
  every button it would race is disabled
  (T234). The status region is always on the page, empty until a move runs (A6). Below 641px every control of the form
  is 44px (`2.75rem`), a multi-choice checkbox row too, its label filling the row as flow 02's Remember me does (A8), a
  section pads 16px, and the bar stacks, the move on top.
- **The check line** (`SubmitCheck`, `.submit-check`) above the bar, on Log an activity and on the author's draft on the
  activity page, plain text, not live: what the move will do, by the target state's label and the person's name (C11;
  `FilingWords.CheckText`, the one wording): "When you submit: it goes to Fatima Khumalo's
  Activity inbox and stays Requested until Fatima Khumalo acts on it.", "… the Activity inbox of the assessor you name,
  and stays Requested until that assessor acts on it.", "When you log it: it is Logged at once, and credits nothing.
  Nobody else acts on it.", with " Filed today, 20 days after the encounter: it will be recorded as late." when it will.
- **Log an activity** is the instrument picker with no `?type`: a card a group (`InstrumentPicker`), "Rated by an
  assessor", "Discussed or reviewed, not rated", "Logged by you" (`ActivityTypeShape`), each with its count and one line,
  its types as `.instrument-link`s to `/activities/new?type=<key>`; an empty group is not drawn. With `?type` it is that
  type's form under "<type> · Choose another type". With `?from=<id>` of the caller's own declined request it is the
  copy (`GetFileAgainSourceQuery`), under an info notice with no role (A14). The header is drawn from the first render; a
  failed read is the `StatePanel` error with Try again, in the page's words, never an exception's. Choosing a type, or
  "Choose another type", keeps the page, so FocusOnNavigate does not run: the h1 takes the focus once the new address has
  loaded (`PageFocus.FocusHeadingAsync`, A4). With nothing the caller may file, the picker is an empty state, "Nothing can
  be filed yet." (G7).
- **Outcomes** go to the activity's page as its notice (`ActivityNotices`): the move's result (`MoveOutcome`), then whose
  inbox it is in ("It is in Fatima Khumalo's Activity inbox.", or after Save draft "It is in nobody's inbox until you
  submit it."). A submit refused straight after the create hands the activity's page the refusal's own words and the
  fields it named (`ActivityNotice.Refusal`, `RefusedFieldKeys`), from which that page builds its summary (§ Alerts). A
  refused create stays: the `RefusalSummary` ("Nothing was saved." · "Everything you typed is kept below."), each line
  a link to its input.

### A form in a note panel (T376, flow 12, F11, M8, M9, M10, S22)

- **A form opened in place on a detail page** (Add a role…, Record training) is a `.detail-card.note-panel` under its
  trigger, `.note-panel--form` spacing its own parts 24px apart. Its trigger has `aria-expanded`, and `aria-controls` only
  while the panel exists; the panel is not a group, its fieldset is. A form in a note panel leaves with Cancel (a quiet
  button, `.btn-quiet`), which closes it and gives the focus back to the trigger; a note with Keep. Opened, its first
  control takes the focus (P03: the first radio).
- **Radios with help**: a `fieldset.form-group.choice-group.choice-help-stack` of `.form-check` (a field-level fieldset is
  a form group, T188), each help a `p.page-subtitle.choice-help` after the label, outside it, named by its input's
  `aria-describedby`. `.choice-stack` stays the MSF Kind radios' (M9).
- **A read-out** (M8): a value shown in a field's place is `dl.form-group`, its label the `dt`, its value
  `dd.readonly-value`, its help `dd.field-help` (Add a role…'s Speciality "Already held by Thandi Zulu.", or "The only
  speciality ‹institution› has adopted."). A choice with one option is a read-out, not a one-option select (S13).
- **A refusal of one field** shows beside its field, the field marked (`aria-invalid` on each input; a radio group's
  `fieldset` takes `.choice-group.is-invalid`), and the field takes the focus, with no `RefusalSummary`: the stated
  exception (S22). A refusal of who may act shows in the section's result instead.
- **Its second instance, Repeat this section…** (flow 21, A6, S21): inside a section's editor in the builder, `h5`
  "Repeat ‹section›", Cancel `.btn-quiet`. Its refusals are several lines at once, each a `p.validation-message` inside one
  `‹input›-refusal` container under the number, first in its `aria-describedby`; no summary, no tab count (§ Builder
  layout).

**The assessor training form** (T376, flow 12, lane T; T03–T07) is the user page's note panel (§ Page-level patterns,
Detail page): Training status * as a `fieldset.form-group.choice-row.choice-group` of four `.form-check` radios (Not
started, In training, Provisional (awaiting sign-off), Trained), each named by its label and described by the group's
help (a `p.page-subtitle` after the radios, outside their labels); Training completed, a date, only once a finished status
(Provisional or Trained) is chosen, with its built help; Qualifications *; then a quiet Cancel and Save training. A refusal
is said under its field, "Choose the training status." and "Type the qualifications, as they should read.", the field
marked on its inputs (`aria-invalid` on each radio and on the textarea, never on the fieldset, which does not support
it) and the group by `.choice-group.is-invalid`; the focus goes to the first refused field (the first radio), with no
summary. The page's check and the validator say the same words (`AssessorTrainingWords`).

## Card system

```css
.detail-card                  /* surface, padding var(--space-lg), border+shadow */
.detail-card--compact         /* padding var(--space-md) */
.detail-card--header          /* padded header strip only */
.detail-card--empty           /* dashed border, centred muted text, var(--space-xl) */
.detail-card--empty-compact   /* dashed border, centred, var(--space-md) */
.detail-card--empty-compact[tabindex]:focus-visible /* focus ring, for an empty state the page moves the focus to (T222) */
.detail-card--emphasis        /* left 4px solid accent stripe, --secondary-color */
.detail-card--warning         /* left 4px solid accent stripe, --warning-color */
```

- `.detail-card h3` has a bottom border and primary colour — gives the card a titled strip.
- Cards are the building block of dashboards and detail pages. Anywhere you want to group fields inside a page, reach for a card.
- The empty-state card uses a dashed border so it reads as "nothing yet" at a glance.
- **A form with nothing left to offer is replaced by its empty state** (T222). When a form's one required picker would
  be empty (the curriculum item editor's Add form, once every EPA the item could name is already on the curriculum), the
  form is not rendered with an empty select and a live submit button. Under the form's heading, a
  `div.detail-card.detail-card--empty-compact` says that nothing is left, in the words of what the form would have made,
  and what would have to change for there to be something. It has `tabindex="-1"`: when the action that emptied the
  picker took its own button away with the form (the last Add), the page moves the focus to it in `OnAfterRenderAsync`,
  and it starts with that action's result ("Curriculum item added.", or a refusal in `.text-danger`), so the focus reads
  the result out where the operator is. A status alert that arrives already filled just as the focus moves may not be
  read at all (T222 review). The page's usual result alert still shows at the top.

## Dashboard layout grid

> **Amended 2026-09-27, T335, flow 01:** three counted tracks, not auto-fit (the round-2 review, S22(b)); a card's title is
> an `<h2>`, and its rows are `.list-row` (T328).

Dashboards use one shared grid so every role page looks like the same product.

```css
.dashboard-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));   /* three tracks from 1100px */
  gap: var(--space-lg);
  align-items: start;
}
.dashboard-grid > * { min-width: 0; }                  /* a card's content never widens its track */

.dashboard-span-2 { grid-column: span 2; }
.dashboard-span-3 { grid-column: 1 / -1; }             /* the whole row, at every width */

@media (max-width: 1099.98px) { .dashboard-grid { grid-template-columns: repeat(2, minmax(0, 1fr)); } }
@media (max-width: 900px)     { .dashboard-grid { grid-template-columns: minmax(0, 1fr); }
                                .dashboard-span-2, .dashboard-span-3 { grid-column: auto; } }
```

**Three tracks at 1280px.** Until T335 the grid was `repeat(auto-fit, minmax(min(320px, 100%), 1fr))`. Three 320px
tracks and two gaps need 1,008px, and at 1280px the content column is 974px (1280 less the 250px sidebar and the article's
32px and 24px sides): Home had two tracks there, and a card spanning three added a third the grid had no room for. So the
tracks are counted: three from 1100px (a 794px column, 249px tracks), two from 901px to 1099px, and one at 900px and
below. A card spanning three takes the whole row at every width, so it never adds a track. `Design/NarrowLayoutTests`
pins the three rules.

Dashboard widget classes (added in T011):

```css
.dashboard-metric         /* flex column, gap xs */
.dashboard-metric-value   /* 2rem bold, --primary-color */
.dashboard-metric-label   /* 0.9rem, --muted-text */

.progress-bar             /* 0.5rem tall, rounded, --hover-bg background */
.progress-bar-fill        /* fills parent height, --secondary-color */
.progress-bar-fill.is-complete  /* --success-color */

.progress-row             /* one titled figure + bar + meta line; margin-bottom sm (T130) */
.progress-row-head        /* flex, space-between, baseline: label left, "n of m" right */
.progress-row-meta        /* muted, 0.85rem, margin-top xs: the explanatory line under a figure */
.progress-group-title     /* heading that splits a page of progress cards into groups ("Each semester", "Once a year") */
```

`.progress-row-*` was promoted in T130 from the inline `display:flex;justify-content:space-between` row that had spread
across six progress surfaces, past the four-dashboard threshold below. Use it for any "label · n of m · bar" figure.
Give every `.progress-bar` `role="progressbar"` with `aria-valuemin`, `aria-valuemax`, `aria-valuenow` and an
`aria-label` that states the figure in words. A bar is decoration without them — except a bar inside a figure whose
words already state it, which is `aria-hidden` (Targets by EPA: "2 of 5" over "registrars met this semester", then the
bar; T358, round 3 item 31).

Curriculum progress figures (T130) are always **a count against a target for a named window**: "2 of 3 this semester",
"1 of 1 in 2026", "4 of 9 trainees met". Never a lifetime total, and never a mean percentage across trainees. Say
"training year N" for `TraineeProfile.GetStage` and "Semester S, YYYY" / "YYYY academic year" for a quota window:
the two are different concepts (D17), and the bare word "year" beside both is ambiguous. When a target is waived
under the College's D14 rule, show the count and the date targets start, never a fraction and bar. When the programme's
end waives it (D49, T209: it ended in the window before the window's last month, or the window is after the end), show
the count and why ("the programme ended part-way through", "after the programme ended"), never a fraction, a bar, "short"
or "targets start with": the targets did not start later, they stopped.

**The progress figures (T355, flow 05, R3).** A figure is a count against a target for a named window: "1 of 3 this
semester", "0 of 1 in 2026", "1 of 10 EPAs met this semester". The decision cadence names its own frame ("Decided each
semester", "Decided once a year", "Decided as opportunity allows", or no label where the item has none: a dash, with "No
decision cadence" for a screen reader). A level names its training year, once per EPA: "Training year 4: level 5, the
minimum each encounter is judged against and your STAR's target." A waived window shows its count and when targets
start ("No target this semester · 2 recorded · targets start with semester 1, 2027"), never a fraction or a bar. Never
"n / m", a percentage or a lifetime total; never the bare word "year" beside a training year and an academic year. The
words are `Shared/Progress/ProgressWords`, the one class Home, My progress and the EPA page say a count in; dates are
ISO (D1).

My progress (`Pages/Portfolio/MyProgress.razor`) is three parts under its header ("Training year 4 · Semester 2, 2026"):
"This period" (`section.period-card`, `h2#period-h`), the two figures over their labels, the semester's ends line
(`.period-ends`, "Semester 2, 2026 ends on 2026-12-31."; December has no form of its own, T429), then the training-year line
and MSF's line (`.period-lines`, each term in `.period-line-term`); "Your EPAs" (`section.index-section`), the index,
`Shared/Progress/EpaProgressTable`: one stacked table per group, its caption the group ("Each semester · 10 EPAs",
`.clinic-table .index-caption`, which must outrank the built caption rule), each row's EPA a row header whose name links
to the EPA's page, its count cell a figure, a bar and a line (`.count-cell`, `.count-figure`, `.count-meta`), "Committee
decides", and its STAR against the training year (`.verdict-cell`: the standing's verdict badge and the level, or "Not
loaded" when the standing's read failed); then "No longer in use", the paused EPAs, `tr.is-paused` with the paused mark,
and why each is not counted. The part-way and not-started notices are info Alerts above This period (the December notice went with T429). The
trajectories are on the EPA pages, not here. Loading says "Loading My progress." in a status that is always on the page;
a failed read is "Could not load your progress. …" with Try again, which answers into This period's heading, never the
exception's text (T329). A section's own read fails in place: MSF's as a line (`p.section-error`, no button), the
standing's as the panel's alert with its own Try again, answering into `#standing-h`.

The three staff dashboards' Registrars and Targets by EPA cards (CommitteeMember, SpecialityAdmin and SubSpecialityAdmin;
one `RegistrarRoster`, one `EpaTargetCoverageList`) count the current registrars in the acting role's scope
(`ProgrammeScope`, then `TraineeScopeResolver.KeepCurrentAsync`, T238; T290 for the committee): an active profile on an
account that still holds Trainee and that an administrator has not locked (T268). So an erased trainee's pseudonym, a
profile that outlived its Trainee role and a locked trainee are in no "n of m" and on no card. None is counted as
inactive: there is no "Trainees in programme" tile and no "inactive" anywhere (2026-10-05, T358, flow 06, Q10); the
admin trainees list is where such a profile is seen, and ended.

**Targets by EPA** (`EpaTargetCoverageList`, `.coverage-row`; R2-Home c1, c8, c11): one title on every Home. Its rule
line is "Fewest registrars met first. Semester 2, 2026 ends on 2026-12-31.", after the one exemption wording when any is.
A row is the EPA's name, a link to Programme trainees filtered Short on it with the figure in words hidden after it (or
text when every registrar has met it), over its cadence ("3 per semester", "1 per academic year", " · Kgosi Kgari
Teaching Hospital's own"); then the figure in its own column over its caption, and the bar. The EPAs come fewest
registrars met first, then by code. At 900px and below both `.roster-row` and `.coverage-row` are one column, where the
dashboard grid is (round 3 item 21; `StylesheetRuleTests.Flow06Homes`).

**The programme's figures** (T358): a registrar's figure is "n of m" over its window; the programme's is "n of m" over
"registrars met this semester" or "registrars met in 2026". One exemption wording: "1 registrar exempt this period, not
counted", and on the row "Exempt this period" and why, in words. Ties by surname, then first name (T298).

Each dashboard card is a `<DashboardCard>` — a shared component that wraps `.detail-card` and adds `Title`, `Icon` (Lucide name), `Emphasis` / `Warning` (left stripe variants), and `Span` (1/2/3, the `.dashboard-span-*` modifiers). A card is never one link: it has no `Href` (T280; removed by T357). Reach for `<DashboardCard>` first; drop to raw `<div class="detail-card">` only when the card does not have a titled strip. At 900px and below the `.dashboard-grid` is a single column.

- **Its title is an `<h2 class="dashboard-card-title">`** (2026-09-27, T335, flow 01): the icon, the words and, where the
  card counts something, the count as a badge, `badge-submitted` unless the card says otherwise (`BadgeTone`: a count of
  people takes `badge-draft`, the oversight Homes, T358, D10): a figure read as words (`Count` with `CountWords`,
  the Trainee's "Needs you 2", ", 2 items"), or the words themselves (`BadgeWords`, the Assessor's "2 waiting, 1
  overdue"; T350, note 13). Home's `<h1>` is the page's one; until T335 the cards' `<h3>` skipped a level. A card
  draws one stripe: `Warning` in place of `Emphasis`, never both (T350, nit T15); with a `HeadingId` it is a
  `section` named by its title.
- **`IsLoading`** draws the card as its title and a skeleton (`.dashboard-card-skeleton`, three lines, `aria-hidden`),
  and not its content. A card that links is not a link while it loads, and a count is not shown: nothing is offered
  before the read returns (R2-Landing-Loading). Nor is a stripe drawn: a card's tone can be the read's (Waiting for
  assessors' warning is its overdue count), so until T368 the skeleton wore the emphasis stripe of a card about to warn.
- **A row of a card's list is `li.list-row`**: flex, space-between, baseline, a small gap and `--space-xs` above and below;
  a badge keeps its pill. A row of buttons is `.actions-cell`, and figures side by side `.dashboard-metric-row`. Until
  T335 (T328) each dashboard wrote its rows as inline `display:flex` styles; `WaitingCardsTests` finds none left.

T011 mandates this grid for every role dashboard — do not hand-roll a different one per role.

## Builder layout

> **Rewritten 2026-11-10, T398, flow 17 (lane C):** the tabs pattern, the version strip, the editor in place, the read
> in words above the JSON, the Publish tab. Round 3's Spec § 6, with round 2's DESIGN.md text where round 3 points back.
> **Flow 21 (2026-12-02, T420):** the builder's editors. A condition on a section or a field, Move to section…, Repeat
> this section…, the workflow edited as tables with a derived diagram, the credit rules as cards, the JSON behind Edit as
> JSON, and a new type copied from a published one. `round-2-review.md`'s DESIGN.md changes 1–12 and `R3-0-spec-3` § 5,
> as built (`design/flows/21-builder-editors/build-lane-{a,b,c,d}-notes.md`, `build-s0-notes.md`).

The activity type builder (`ActivityTypeEdit.razor` with `ActivityTypeEdit.razor.cs`; words in `ActivityTypeEditWords`
and § 0's `ActivityTypeWords`; refusals in `BuilderRefusal`) is a `.user-page.activity-type-page` under `PageHeader`.

```css
.tab-bar           /* the tabs pattern: a one-row grid of tabs on the page ground, an underline on the selected */
.tab-bar-tab       /* a tab: 44px high, equal tracks where the page's column is under 34rem; [aria-selected="true"] is underlined and bold */
.builder-two-col   /* the Form tab's editor column and live preview, side by side from 1116px */
.form-outline, .outline-section, .outline-section-head, .field-row, .field-row-label, .field-row-meta,
.field-editor-inplace, .is-editing, .is-refused   /* the outline (S2) */
.builder-owner-line, .builder-strip               /* the header's owner line, the version strip */
.condition-row     /* flow 21: a condition, a fieldset with its legend "Condition ‹n›", a hairline between rows (R2) */
.kept-rule         /* flow 21: a rule kept as written, a nested list, each level indented on a hairline (S1) */
.shown-part, .section-part   /* flow 21: the Shown and Section fieldsets, whose controls are 44px below 641px */
.workflow-diagram, .wd-lr, .wd-tb, .wd-tb-1, .wd-tb-narrow, .wd-fit-1 … .wd-fit-4, .wd-fit-none, .wd-box, .wd-box--final, .wd-box--apart,
.wd-label, .wd-tag, .wd-edge, .wd-head, .wd-move   /* flow 21: the derived diagram, its two drawings and their marks */
```

- **The header.** No Back to list: the trail is the way back. The subtitle "What a registrar fills in, who moves it on,
  and what it counts towards." and under it the owner line (`.builder-owner-line`): whose type in words, then its scope,
  "Kgosi Kgari Teaching Hospital · Institution", "CPSA · Speciality · Paediatrics" (the College by its short code), "The
  platform · Global". A writer's actions: Save draft (`btn-primary`), Publish (`btn-success`) and, with a saved draft,
  Discard draft… (`btn-outline`, `aria-haspopup="dialog"`). Without a draft Publish is `aria-disabled="true"` with "Save a
  draft to publish." beside it by `aria-describedby`, and inert (S5). Titles: "New activity type", a writer's "Edit ‹name›",
  a reader's the name alone, "Activity type" while loading or after a failed read, "Activity type unavailable".
- **Copy to a new type** (flow 21, T16, R3-F10): on a published, saved type that no release writes, the header offers
  `a.btn.btn-outline#copy-to-new-type` "Copy to a new type", to a writer after Discard draft…'s place and to a reader as
  the one action (`OffersCopy`). It is a link to `/admin/activity-types/new?from=‹id›`, no dialog; while the page holds
  unsaved edits it carries `aria-haspopup="dialog"` and asks first (`ConfirmDialog`: "Copy ‹name› without your edits?",
  "Your edits on this page are not saved. A copy starts from the published version, and leaving this page loses them.
  Save draft first to keep them.", Copy without them, Keep editing, which returns the focus to the link; S12 d).
- **A new type from an existing one** (`?from=‹id›`, Q18, T17, S12). The page copies exactly what the list's dialog
  offers: a published, not system-managed type on the caller's own list (`ActivityTypeListRule`); any other id is the
  page's Unavailable. It copies the published version's form, workflow, credit rules and display fields, never a staged
  draft, and starts as a new type does: the caller's first writable scope, Active, Key blank, Description blank, no
  instrument, never `SystemManaged`, Name "‹source› (copy)". Above the strip a standing info `Alert` (no role) reads "A
  copy of ‹source›, version ‹n›. Nothing is saved until you press Save draft." Until its first save "This tool is" is
  required, opens on "Choose what this type is" (kept apart from "Not a WBA instrument"), and its help is led by "Not
  copied: choose what this type is. ‹source› is ‹instrument | not a WBA instrument›."; left unchosen, Save draft refuses
  before sending, "Choose what this type is." at the select and "Details: Choose what this type is." in the summary
  (R3-F05–F09). After the save the notice goes and the select is the ordinary one. A changed `?from` on the same page
  reads the source again. The page's arrival focus is the core page's (R3-F05's Key focus is not built).
- **A name another type holds** (T18, S13): Save draft refuses, for a new type or a changed name only, a name (trimmed,
  ordinal, case ignored) that another type on the caller's list holds: "Another activity type, ‹key› (‹owner›), is
  already named '‹name›'. Give this one another name." at Name and in the summary after "Details:". Its limit: a type the
  caller cannot read may share the name (T423).
- **One result region** (`ActionResult`) under the header and above the tabs at every width: a result, a failure, the
  guard's sentence or the refusal summary. A result stays until the next save, publish or discard; a tab press is none of
  them (E02b). Then a reader's standing notice (T300's words, or a system-managed type's release notice, or its words
  notice to whoever may change them, T407: no role), the
  version strip (`dl.detail-list.builder-strip`, no `aria-label`: "Versions" is a heading on the Publish tab and a
  reader's Details; Published "Version 1, 2026-11-05, Nolwazi Mbatha" or "Not published"; Draft "Saved 2026-11-05 by
  Nolwazi Mbatha" or "None"), and T18's note on a seed-owned type with a draft. People are named only to a caller the
  type's scope admits: a reader from outside it reads "Version 1, 2026-11-05" and "Saved 2026-11-05", the seeder still
  "Wombat's catalogue" (the fix pass, S-2).
- **The tabs pattern** (Q1, T280). `div.tab-bar[role="tablist"][aria-label="Parts of this activity type"]` stands on the
  page ground above the card, and the card is the tabpanel (`role="tabpanel"`, `aria-labelledby` its tab, `tabindex="0"`
  only when it holds no control). Each tab a `button[role="tab"]` with `aria-selected`, a roving `tabindex` (0 on the
  selected) and `aria-controls` on the selected only. Left, Right, Home and End move the focus (read in C#;
  `wombat.js` keeps these four alone from scrolling the page, never Tab); Enter or Space selects. A writer has five tabs,
  Details, Form, Workflow, Credit, Publish; a reader four (no Publish; the versions close a reader's Details). A new type
  opens on Details, an existing one on Form; a save keeps the tab; Publish lands on the tab it was pressed from (Q20). A
  tab with refusals carries its count inside its name, `Form <span class="badge badge-declined">1<span> problem</span></span>`
  ("Form 1 problem"); where the page's column is under 46rem the word is visually hidden and the number shown (R1). The
  tracks and the word go by the column's width, not the viewport's: `.activity-type-page` is a size container
  (`builder-page`), the tabs take equal tracks under 34rem, and the bar is one row at every width (T398's sweep: from 641
  to about 720px the sidebar left five tabs 335px for their 416px, and four counts with their word took the bar to 710px,
  past the column up to a 1000px viewport). No tab has an `aria-label` or an `aria-describedby`.
- **Details.** Q14's line "Saved with Save draft, not with Publish: a change here reaches everyone when you save.", then
  "* marks a field you must fill in." Key (a read-out "Fixed: version 1 is published." once published), Name, Scope (a
  read-out "The one scope you can write in." where one is offered; else a `fieldset.choice-group[role="radiogroup"]
  [aria-required="true"]` with the target under it), This tool is, Description with its counter to 2,000 characters,
  Active with "An inactive type is not offered to anyone filing an activity. Activities already filed are not changed."
  A reader's is a `dl.detail-list` and the versions.
- **Form.** The card (`.form-container`, the size container `builder`) holds the Show choice and `.builder-two-col`. The
  columns collapse by the width of the card, not the viewport's (T266): under 46.5rem of it (up to 1115px) they stack and
  the CSS-only choice "Edit the form" / "Preview" ("The form" to a reader) hides the unchosen column (C2); from 1116px both
  stand and the choice is hidden. The left column: `h2` Form settings, by label with the key after ("Date delivered
  (delivered_on)"; a setting at a deleted field is dropped at save, T133, Q18), then `h2` Sections and fields and the
  outline. The right column: `h2` Live preview over the shared `ActivityForm` (`SectionHeadingLevel="3"`, the type's own
  EPAs by `EpaOptions`, S8) and the preview's person line under a User field, drawn only while the preview shows that
  field (T424: a field its condition hides has no line, as the filing page draws no picker for it).
- **The outline** (S2, S27). A section is a `section.outline-section`: its head on `--header-bg` (the title an `h3`
  alone, its key a `p.field-row-meta > code`, then Edit, Up, Down, Delete in a `div.actions-cell`), its fields a
  `ul.list-unstyled` of `li.field-row` (the label, then type, "Names an Assessor", key and Required, then the buttons).
  Every button is named for its row ("Move field Topic up"). **The editor opens in place**, one at a time, under its row:
  a field's is an `li.field-editor-inplace` directly after its row, with its `h4` and no `role`; a section's a
  `div.field-editor-inplace[role="group"]` under its head. Edit becomes Done (`aria-expanded`, `aria-controls` the editor);
  Edit focuses the editor's first input, Done gives the focus back to Edit. Add field adds the row and opens its editor,
  Field key focused (S13). Delete is an outline button that asks nothing (Q8); the focus goes to the next row's Edit, else
  Add field (a section's Delete: the next section's Edit, else Add section). The open row and its editor share a 4px
  stripe in the action blue, a refused row a danger stripe with its
  words under it (a Highlight or CanvasText edge in a contrast theme, S28). A section's words stand in its head
  (`#sec-N-refusal`), and its editor's Section key, where the summary's line lands, is `aria-invalid` and described by
  them, as a field's key is by its own. **Up on the first row and Down on the last are natively `disabled`**: a position,
  not an action withheld for a reason (§ Button system's `aria-disabled` rule), as the boards draw it; the move places the
  focus on the moved button, or its twin at an end. Above 20 fields in the form each section's head
  offers "Hide fields" / "Show fields" ("Hide fields of section ‹title›"), `aria-controls` its list, no `aria-expanded`;
  every section starts open.
- **Shown: a section's or a field's condition** (flow 21, lane A; Q3, Q4, T1–T5, R3-A01–A18). A closed row reads its
  condition in words under its meta line (`ConditionRead`: "Shown when Audience is Registrars.", or "Shown by a rule kept
  as written: two levels deep."); the read is not drawn while that row's editor is open, but a kept rule's line stands.
  A field's editor ends, after Who fills in this field and Required, with **Shown** and then **Section**; a section's,
  after Who fills in this section, with **Shown** and then **Repeat this section…**. Shown is
  `fieldset.shown-part` (legend "Shown"; an inner legend "Show this field / section", visually hidden, so it is read
  once) with the radios Always / Only when…. Only when… draws a condition a row, each a `fieldset.condition-row` with
  its legend "Condition ‹n›" holding a `.form-grid` of Field (a select of the form's fields by label and key, in an
  `optgroup` a section, leaving out the field itself and, for a section, its own fields), Test (`ShowIf.OperatorsFor`
  in words: is, is not, is more than, is less than, is filled in, is not filled in on a number; is, is not and the two
  filled-in tests on text, a choice, a date and an EPA, "includes" / "does not include" on a multi-choice; ticked /
  unticked on a Checkbox; the two filled-in tests alone on anything else), Value (by the field's type: a select of its
  options, its EPAs or ticked / unticked, a text input with `inputmode="decimal"` for a number or a Scale (sent as typed), a
  date input for a date, else a text input; "No value: this
  test needs none." for the filled-in tests) and Remove, numbered, from two rows. From two rows "all of these hold" /
  "any of these hold" join them; the read follows under the rows ("Shown when any of: Audience is Registrars; Audience
  is Interns.", or "all of: …"), an "is not" row reading ", or is blank" (Q17), a field named by its label, with its section in brackets
  only where another field has the same label (Q20). Add a condition adds a row, its Field focused. Two rows that can
  never all hold draw a warning in the part, standing text with no role (M11, A12): an `Alert Kind="warning"
  Role=""` (§ Alerts). Always keeps the rows until
  Save draft and says so ("Your condition is kept until you save the draft: choose Only when… to bring it back."; S20).
- **Kept as written** (Q12). A rule the rows cannot hold (more than one group level, Depth 3 or 4) is kept verbatim: its
  Shown part draws the rule as a nested `ul.kept-rule[role="list"]` (each level an `li[role="listitem"]`), then reads
  "This rule is ‹n› levels deep, and this editor writes one. Wombat keeps it as written."; "Edit this rule as JSON" / "Close
  the JSON" (`aria-expanded`, `aria-controls` `kj-‹owner›`; its box `kj-‹owner›-json`, laid out by Wombat, read at Save
  draft, a parse error under the box) and "Replace it", which draws rows and "The rule kept as written goes when you save
  the draft." with "Put back the kept rule". The buttons' names begin with their words (WCAG 2.5.3). The page and the
  server agree on depth: `ShowIf.MaxGroupLevels` is 3 (`MaxDepth` 4); deeper is refused.
- **Section: Move to…** (Q6, A10, S1, S2): `fieldset.section-part` on a field's editor. Move to is a select of the other
  sections by title, "Move" `aria-disabled` with "Choose a section to move it to." until one is chosen, then "Move to
  ‹section›". A section whose own condition reads the field is not offered, the help saying why ("‹S› is not offered: its
  condition reads ‹F›, so ‹F› would hide it and it would never open."). The field moves to the section's end, keeping
  its key and conditions, its editor open and the focus on its `h4`, whose `aria-describedby` names the `role="status"`
  line "Moved to ‹section›, at its end." until the next change. In its place: on a one-section form "This form has one
  section, so ‹F› cannot move. Add a section to move it."; for a section's only field "‹F› is the only field in ‹S›, and a
  section needs at least one. Add another field to ‹S› first."; with every other section's condition reading it "‹F›
  cannot move: every other section's condition reads it." No select then.
- **Repeat this section…** (Q10, A6, A7, Q15, S6, N18; R3-C01–C07): a writer's only, under a section's Shown. It opens
  DESIGN.md's form in a note panel (§ Form system), `.detail-card.note-panel.note-panel--form#rp-‹owner›`, its trigger
  `aria-expanded` and `aria-controls` only while the panel exists; `h5` "Repeat ‹section›", "How many times" (required,
  focused, "From 2 to 10. …"), the line on Required and conditions, then "Repeat" while the number is refused and "Repeat
  N times" once it is accepted, whatever else refuses (S-6), and a quiet Cancel. Once the number is accepted (on change),
  the panel lists what it will write, "It will write these sections in place of ‹section›:", a line a copy. It refuses
  before writing, each a `p.validation-message` under the input inside one `‹input›-refusal` container, first in its
  description, with no summary and no tab count: the number; a form setting in the section (one sentence, A7); a
  reference from outside the section to a field it would rekey (Q15: never repointed); a key the form already holds; a
  blank key; and a workflow or credit JSON that does not read. Written, the section becomes N ordinary sections in
  place (`‹key›_n`, `‹key›_n_‹field›`, "‹title› n"; Required on the first copy only; its conditions and `field:` parts
  renamed to the copy's fields), the panel gone, the focus on the first copy's `h3` (`tabindex="-1"`), which names the
  status line `st-sec-‹n›` ("Wrote 3 sections: … Nothing is saved until Save draft.") until the form is read again.
- **The preview's hidden line** (T3, A9): under `h2` Live preview and outside `ActivityForm`, "Hidden now by its
  condition: ‹the hidden sections and fields, in form order›." (joined "A and B"; form order decided by the operator
  2026-12-03, as the reader meets them top to bottom), so a field the preview leaves out
  is said, not just missing. `ActivityForm`, the line and `SchemaValidator` read one evaluator (`ShowIf`), settled as the
  save settles it: a hidden field's value decides no other condition (T425).
- **A hidden field's value is dropped at the save, and recorded** (T425, the operator 2026-12-03: "Drop, but record
  it"). The filing page keeps what was typed into a field its condition then hides, so changing the answer back shows it
  again with its value; the save (create, Save draft, any move) stores the data without it (`ShowIf.DropHidden`), before
  validation and the gates, so the activity's page, its PDF and an export never hold an answer the form did not ask
  for. No drop is silent: a create's or a move's history row keeps the dropped values (`DroppedJson`) and the history
  names the fields ("Removed when hidden: ‹labels›", § the activity page's history); a draft save that drops one writes a
  history row of its own, "Saved as a draft" in its state, which is no move, and the audit log names the fields only
  (`ActivityHiddenValuesDropped`, never the values). The form says nothing before the save: a hidden field is absent, as
  before. Conditions read a hidden field as blank, on the page and at the save alike:
  "Room when Venue is set" hides Room once Venue is hidden, whatever Venue still holds. A field a `field:` rule names may
  carry no condition, nor sit in a section that does (T425 review; the save refuses it at the Shown part: "It decides who
  acts on the activity (a field: rule names it), so no condition may hide it: …. Choose Always."), so a drop never
  removes the person an activity waits on.
- **Who fills it in** (T418). A writer's section editor ends with "Who fills in this section" and a field's (before
  Required) with "Who fills in this field": a full-width `input.form-control.font-mono` holding the `editable_by` rule as
  written in the actor grammar (`subject`, `creator`, `role:`, `scope:`, `field:`, `+`, `|`), blank for the usual. Under
  it the grammar as help, then the read (`#…-editable-by-reads`, a `small.page-subtitle`): the default's words when blank
  ("The registrar, or whoever filed it (the usual).", "Whoever fills in its section (the usual)."), "Reads: ‹words›." by
  `ActorRuleWords`, or "Wombat cannot put this rule in words; it is saved as written."; the input is described by its
  refusal, its help and its read, in that order. Save draft and Publish refuse before sending a rule that does not parse,
  names a role or scope Wombat does not hold, or a `field:` that is not a person field of the draft, in words at the
  input and a summary line "Form, section ‹title›: Who fills it in: …" or "Form, field ‹label›: Who fills it in: …" that
  lands on the input; the save refuses an unknown role or scope too (`ActorRuleNames`, `RefusalKind.UnknownActorName`),
  worded and placed alike. A reader's settings list it as "Who fills it in", in words, else the rule in `<code>`. A workflow
  state's `editable_by` has the same input (`ActorRuleInput`), "Who may write the form in this state", in the state's
  editor on the Workflow tab, its help T418's with the last sentence replaced by "Each section's and field's own rule
  still applies: a person must meet both."; a final state has none. Its read, in the States table and a reader's
  "States, as saved" (`Workflow.WritersIn`, one function for both): the usual "The registrar, or whoever filed it (the
  usual).", a rule in words ("The person Assessor names"), "Nobody: it is final.", or "Nobody: no move leaves it.".
  Ticking Final clears a state's rule and says so in a `role="status"` line ("Final removes its rule, ‹rule›: …
  Untick Final before you save to keep it."); unticking before the save puts it back (A2, S5).
- **Workflow** (flow 21, lane C; Q1, Q2, Q7, Q8, Q19; R3-D01–D22). A writer edits the workflow as tables
  (`WorkflowEditor`, inside `.workflow-readout`): the states on one line; the select "A new activity starts in"
  (`wf-start`, a stale key offered as "‹key› (not a state)"); `h3` States over a captioned table (State, Kind, "Who may
  write the form in it", actions); Add state; `h3` Moves over a captioned table (Move, From, To, Who moves it, Checks,
  Note, Fields required, actions; with no moves its header and one spanning row, "No moves: an activity of this type is
  finished when it is filed."); Add move. Each row header is the label over its key; each row offers Edit / Done and
  Delete named for it ("Edit state Draft", "Done with move Log"), Delete asking nothing. **The editor opens in place**
  as the next row's spanning cell, both rows `tr.is-editing`; one editor is open at a time across states, moves and Edit
  as JSON (N12). A state's editor (`se-‹key›`, `role="group"`, `h4` "State ‹label›"): Key (renaming it renames the start
  and every From and To, T9), Label, Final (a checkbox with its help), and Who may write the form in this state (none on
  a final state). A move's (`me-‹key›`): Key (its help says the name is made from it), From as checkboxes of the
  non-final states ("A final state is not offered: nothing moves on from it."; a stale tick kept and named), To, Who
  moves it (`ActorRuleInput`, its help T418's ending "… + for both.", Q19) with **Fill with** chips after it (§ Button
  system), How much of the form it checks, A note is required, and Fields required by section (a missing key kept
  ticked, "‹key› (not in the form)"). Add state adds "New state" (`state_‹n›`), Add move "Move ‹n›" (`move_‹n›`), each
  with its editor open and Key focused. A key holds only ASCII letters, digits and `_`; another is refused at Key before
  sending, "Use only letters, digits and _ in a key." (the ids are made from keys). A blank Who on a move writes
  `subject|creator`. A state's or a move's Who is checked as typed (T426): a rule the actor grammar refuses, or one naming
  a role or scope Wombat does not hold, is marked at the box at once (`aria-invalid`, its words first in its
  `aria-describedby`), in the words Save draft gives (`ActorRuleProblem`, the one parse `ActorRuleMatcher`'s rules come
  from), and a good rule clears it, the save's words too. **Deleting a state a move still names** asks nothing (Q8, as
  every Delete in the builder); Save draft then refuses it before sending, in refusal 4's words with the state by the
  label it had: "‹Move› moves to '‹state›', which is not a state of this workflow. Add the state, or change where ‹Move›
  goes." at To, "‹Move› leaves '‹state›', … Add the state, or untick it." at the From tick, each in the move's row and
  as its summary line; a deleted start, "'‹state›' is not a state of this workflow. Choose the state a new one starts
  in." at the start select (T427). Sent through Edit as JSON, the save's refusal reads the same, never the parser's
  "references undeclared … state".
- **The derived diagram** (Q2, A1, M3, S24). Under the tables, `h3` "Drawn from the tables" over a
  `figure.workflow-diagram`: two SVG drawings of the one workflow, left to right (`.wd-lr`) and top to bottom
  (`.wd-tb`), laid out in C# (`WorkflowDiagramLayout`), never stored, never scaled and never scrolled. The figure is a
  size container and carries `wd-fit-‹n›`, the bucket its left-to-right width falls in (260, 530, 800, 1070px: one to
  four columns; `wd-fit-none` never fits); a container query shows the left-to-right drawing only where the card holds
  it at 1:1, else the top-to-bottom one, laid out once for the card at 390 (308px). Under a 308px figure (a 360px phone,
  a 641px window beside the sidebar, 320px for WCAG's reflow) a third, `.wd-tb-1`, one box a row laid out for 238px,
  shows in its place where it differs (the figure's `wd-tb-narrow`; the render sweep). A hidden drawing is `display:
  none`, so one image is in the accessibility tree; both carry `role="img"` and the one name "Workflow: ‹start› to ‹the
  final and end states›". The figcaption is the note ("Drawn by Wombat from the states and moves above, and never
  saved. The tables are the same workflow in words."); the tables are its text. Marks by token: boxes `--input-border`,
  a final box and the arrows `--primary-color`, a state no move reaches dashed ("no move reaches it"), "start" and
  "final" tags `--muted-text`, move names `--text-color` on a surface halo. A writer's only; a reader has no diagram.
- **Credit** (flow 21, lane B; Q11, Q12, T13, S6; R2-E01–E11b, R3-E03–E10). "Credits nothing." and its line, or a
  `section.detail-card` a rule: `h3` "Rule ‹n›" (`rc‹n›`), its sentence (`CreditRuleSentences.For`, one function for the
  card and a reader's read, following the edit live; a literal item named "‹EPA code› ‹EPA title›, in ‹curriculum›",
  national items only, else "curriculum item ‹id›"), Edit / Done "Edit credit rule ‹n›" (`ed-re-‹n›`, `aria-expanded`,
  Done's `aria-controls` the editor) and Delete "Delete credit rule ‹n›", which asks nothing and focuses the next card's
  Edit, else Add. The editor opens in place, one at a time (`div.field-editor-inplace#re-‹n›`, `role="group"`, `h4`):
  Counts (`re-‹n›-counts`, "A whole number, from 1."), Matches through as a `dl.detail-list` read-out of the form's EPA
  field setting, and Level from ("No level", the form's Scale fields by "‹label› (‹key›)", an unbound one "…, no
  scale"). "Add a credit rule" (`cr-add`) is offered with the form's EPA field setting, else `aria-disabled` with "Choose
  the form's EPA field on the Form tab to add a credit rule." beside it, a press doing nothing. A rule the editor cannot
  hold (a fixed level, a literal item, `curriculum_item_field`, both level properties) is a **kept card**: its sentence,
  "Kept as written: ‹property›." for each property the sentence does not word, then "Wombat keeps this rule as written.
  Change it under Edit as JSON.", Delete alone; the card itself is `re-‹n›` with `tabindex="-1"`, the place its refusal
  lands. An edit never touches a kept rule.
- **Edit as JSON** (Q1, T12, N15; `BuilderJsonDisclosure`). On Workflow and Credit the JSON is behind a disclosure
  button, "Edit as JSON" / "Close Edit as JSON" (`wf-json-toggle`, `cr-json-toggle`; `aria-expanded`, `aria-controls`
  `‹id›-region` only while it is open), **closed as the tab opens**. Open, it is the one source: "You are editing the
  JSON below. Close it to edit the tables (the rules), which then read it." stands first, the tables or cards are a read
  with no Edit, Delete or Add (the diagram stays), and the textarea (`wf-json`, `cr-json`, its help "After each save this
  shows the rules as they were saved, laid out by Wombat, one property a line.") holds the text as typed until a save,
  then as saved, laid out (Q13). Closing reads the JSON into the editor on the server and gives the focus to the toggle;
  JSON that does not read as a workflow refuses the close, its words under the box and the focus in it (R3-D14). **While
  the editor cannot write its JSON** (a Who that does not read as a rule; a Counts that is not a whole number), the
  toggle is held: `aria-disabled="true"`, described by "Edit as JSON opens once every Who above reads as a rule: mend
  the one refused first." (`wf-json-waits`) or "Edit as JSON opens once every rule's Counts is a whole number."
  (`cr-json-why`), and a press does nothing. A stored draft whose JSON does not parse opens with Edit as JSON open. A
  reader gets no JSON (Q2).
- **Publish** (a writer's). What publishing the **saved** draft changes, by label (`GetPublishWarnings`), with the pinned
  line. Flow 21 adds (`BuilderPublishWarnings`): "Field 'X' moves from 'A' to 'B'." (a field matched by key across
  sections, never "removed", Q16, M2; a renamed section key matched by position), "Field 'X' moves into 'B', whose rule
  / condition / rule and condition it now follows.", "Field / Section 'X' will be shown only when ‹read›." and "… will
  always be shown.", the rating field a condition can now hide, "State 'X' will be removed. Activities already filed stay
  on their version, in the state they are in." (no version number: the pinned line names it), "Move 'X' will be
  removed." and "Move 'X' will change ‹what›.", and "Credit rule ‹n› will be added: …", "… will be removed: …", "Credit
  rule ‹n› changes from “…” to “…”."; a renamed state or move reads as removed; "Save draft to see what publishing changes." while edits are unsaved (S6); on a first publish "What you are
  publishing"; the versions (`VersionsTable`); and its own "Publish version 2" (`btn-success`).
- **The read in words** (lane B's three read-outs, `HeadingLevel` placing them under their panel's `h2`; Q2, Q3).
  `WorkflowReadout`: the states as one line ("Draft, where a new one starts · Logged, final"), then a `DataTable
  StackWide` captioned "States, as saved" (State, Kind, "Who may write the form in it"; T20, R2-D19), then the moves
  captioned "Moves, as saved", each row header the label over its key, then From ("Draft or Requested"),
  To, Who moves it (`ActorRuleWords`: "The registrar, or whoever filed it"; a rule it cannot word shown as written in
  `<code>`), Checks ("The whole form", "The mover's own fields", "Formats only") and Note ("Required" or "No"); its tables
  stack from 1150px (`.workflow-readout`, flow 21's S3; the catalogue's 1024px stack until then). `CreditReadout`: one sentence a directive, or "Credits nothing."
  with its line. `VersionsTable`: "Published versions", Version, Published (the South African day), By (left out when no
  row names anyone), with "Activities filed under a version stay on it."; "Not published yet." for none. The words are
  computed by the editor query; a `.razor` file never parses a DSL.
- **The builder follows the rule its commands refuse by** (T300, T334). The editor carries `CanWrite` and
  `WritableScopes`; a system-managed type is read-only to everyone. Where `CanWrite` is false the page is a reader's: no
  Save draft, Discard draft… or Publish, no Add, Up, Down or Delete, no dialog; each section and field offers View, its
  settings opening in place as text. **One exception (the operator's F1, 2026-11-10):** a system-managed type that holds
  a draft from before T334 offers Discard draft… alone (`CanDiscardDraft`), with its question, to whoever its scope
  admits; it drops staged work and never changes what is published. **And its words (T407, the operator's "wording
  only", 2026-12-02):** to whoever its scope admits (`CanEditWording`; `CanWrite` stays false) a system-managed type
  offers Save draft, Publish and Discard draft…, under the standing notice "Written by ‹the release›. Only its words can
  be changed here: …" (`#activity-type-wording`) in place of the release notice. Details, Workflow and Credit stay a
  reader's, and on Form the settings read as text, there is no Add, Up, Down or Delete, and each section and field offers
  Edit alone: a section's editor its title as an input, a field's its label, help text and (where it has options) the
  Options box, with "Change only the label after the bar", every key and other setting as text. The server holds the
  rest (`SystemManagedWording`); `ActivityTypeWordingTests` holds the page to it. Flow 21 (S10): every new part tests
  `editor.CanWrite`, never the page's; the wording-only mode reads Shown as text ("Shown" / "Always" or "When …") and
  offers none of the Shown part, Section, Repeat this section…, the workflow editor, the credit editor, Edit as JSON or
  Copy to a new type. A reader is the same: Shown as text, Workflow and Credit as the reads. An unknown id, or one the caller may not read, is the page's own Unavailable.
  `ActivityTypeBuilderAccessTests`, `ActivityTypeTabsTests`, `ActivityTypeOutlineTests` and `ActivityTypeReaderTests` hold
  the page to it.
- New builder affordances reuse the shared button, card, form, alert and validation classes; the builder has no design
  language of its own.

## Alerts, validation, empty states

> **Amended 2026-09-27, T335, flow 01:** an alert's words are body text on its tint, with the kind's colour on the edge
> and the icon (T322); a field's refusal carries the danger icon, and the validation summary reads as a danger alert. An
> alert may carry its own action (`.alert-row`), and a load error offers the read again.

```css
.alert                       /* body text (--text-color) on the tint; 1px edge in the kind's colour, 4px down the left;
                                padding .75rem 1rem .75rem 3rem, radius --radius-md, margin-bottom 1.5rem */
.alert::before               /* the kind's Lucide icon, 20px on the first line, 1rem in: a mask filled with the kind's colour */
.alert-success               /* --success-bg, edge and icon --success-color, circle-check */
.alert-info                  /* --info-bg, edge and icon --secondary-color, info */
.alert-warning               /* --warning-bg, edge and icon --warning-color, triangle-alert */
.alert-danger                /* --danger-bg, edge and icon --danger-color, circle-alert */
.alert-row                   /* inside an alert: its words, then its own action at the right (flex, wrap, centred) */
.alert-row-text              /* the words: flex 1 1 16rem, so the action wraps under them where they need the width */

.validation-message          /* a field's refusal: --danger-color (5.95:1 on white), .875rem, the circle-alert icon
                                (16px, in the text's own colour) hung in a 1.375rem left padding */
.validation-summary-errors   /* Blazor's <ValidationSummary>: read as a danger alert (body text, the stripe, the icon);
                                its <li class="validation-message">s take its colour and no icon of their own */
.input-validation-error      /* a hand-marked invalid input: --danger-color border + 5px left stripe, as Blazor's .invalid (§ Form system, T236) */
.field-warning               /* inline NON-blocking warning under a field, input accepted as typed: --warning-bg, --warning-color left stripe, body text, .85rem (T160 late filing) */
```

- **A semantic colour is never an alert's words** (T322). Until 2026-09-27 each alert was its kind's colour on its own
  tint: success 2.55:1, warning 2.42:1, danger 3.57:1. Now every alert is `--text-color` on the tint (11.2:1 or more),
  and the kind is told three ways: the tint, the edge (3:1 or more, a 4px stripe down the left) and the icon.
  `Design/ContrastTests` holds each kind's rule to that.
- **The icon is the stylesheet's, not the markup's.** `app.css` draws it as a `::before` masked with an inline Lucide
  glyph (a quoted SVG data URI, § Icons) and filled with the kind's colour, so every `<Alert>` has it and no page writes
  one. The words keep a 3rem left padding, clear of it. In a contrast theme the mask is filled with `CanvasText`, as the
  theme would otherwise paint it the colour of the ground.
- **A field's refusal has the icon too**, so a refusal is not told by colour alone. It hangs in the message's left
  padding, so a message that wraps keeps its edge.

- `<Alert>` is announced by its kind unless the caller names a `Role` (T193). `danger` is `role="alert"`, so a refusal
  that appears after Submit is read at once; `warning` and `success` are `role="status"`, because nearly every one
  reports what an action did; `info` has none. Name one where the kind's default is wrong:
  - a refusal shown as a warning is `Role="alert"` (the MSF page's refused link; the activity page's refused-submit
    notice, which arrives with the page already filled, where a `status` is often not read);
  - a warning or success that is **standing page content**, there on every visit (a banner, "credited nothing", a
    suppressed category), is `Role=""`, which renders none, or it is read out each time the page finishes loading.
  - Never hand-write `<div class="alert …">`: it skips the default.
  - **Inside an editor** (flow 21, T420): the never-all-hold warning in a condition's Shown part ("These can never all
    hold, so ‹name› would never show.") is standing text while the rows stand, a warning with no role: an `Alert` with
    `Role=""` (the render sweep's fix; `ConditionPartTests.TheBuilder_WritesNoAlertByHand` reads the builder's sources).
    A copy's "A copy of ‹source›, version ‹n›. …" is a standing `info` `Alert` above the strip.
- **A refusal is shown in its own words** (T213), **and a failure never is** (T399). A page puts a caught exception in
  its error `Alert` through `RefusalText.Of(exception, failed, Logger)` (Components/Shared), never `exception.Message`
  directly: a command's validator refuses with a FluentValidation `ValidationException`, whose message is written for a
  log ("Validation failed: -- Members: … Severity: Error"), and the helper shows each failure's message once instead.
  Every other refusal's message is a sentence already and is shown as it is. A refusal is the audit row's
  (`AuditFailureText.RefusalOf`, T400): a validator's, or an `InvalidOperationException` or `UnauthorizedAccessException`
  thrown by Wombat's own code. Anything else (the framework's "Sequence contains no elements", EF's, a null reference)
  is the page's own fixed sentence, `failed` ("That did not go through, so nothing has changed. Try again, or come back
  in a few minutes."), the exception to the log; the database's failure is `DatabaseFailure.Sentence`. A page that
  judges a refusal by a narrower rule of its own (`CommitteeRefusals`, `InvitationIssueRefusals`, …) calls
  `RefusalText.WordsOf` once it has. Since T399 no page prints a failure's text.
- **An alert already on the page when it loads is not reliably announced**, whatever its role. When a page reloads with
  a refusal and puts focus in a field (sign-in, link account), give the `Alert` an `Id` and have the field name it with
  `aria-describedby`, so the refusal is read with the field. A refusal that names fields gives its `Alert` an `Id` the
  same way, and every field it names points at it (the activity pages, T263, § Form system).
- **An alert that carries its own action** lays its words and the action out in `.alert-row`: the words
  (`.alert-row-text`) take the room, and the button or link sits at the right, wrapping under the words where they need
  the width (2026-09-27, T335, flow 01). Home's load error and its Try again, and the switch's result and its Switch back
  (R2-Landing-Error, R2-Landing-Assessor, R2-Detail-Email).
- **A load error says that nothing changed, and offers the read again** (2026-09-27, T335, flow 01; R2-Landing-Error;
  T329). When the read a page is built on fails, the page shows one `danger` alert with fixed words, the failure's own
  text going to the log, and a Try again that reads again, and draws nothing the read would have filled: no empty state,
  no skeleton, no card. Home's is "**Could not load your Home.** Nothing has changed. Try again, or come back in a few
  minutes." (§ Dashboard page). The wording of a database failure on other pages is T272's.
- `StatePanel.razor` renders three canonical states: loading (skeletons), error (`.alert .alert-danger`), empty (`.detail-card--empty` + optional CTA).
- Every list page handles all three states explicitly. **No more "Loading…" plain text** — that pattern is dead. The
  entrustment decisions list and an audit entry were its last uses, until T266; `PageShapeSmokeTests` scans every page
  for it.
- A field's warning and its predicted refusal never show together. When the page can tell the server will refuse what is
  typed (an encounter date before the trainee's programme started, T192), the field says so as a `.validation-message`
  in place of any `.field-warning`, whose "can still be filed" would contradict it. Both sit in one `role="status"`
  region under the field, present before anything is typed, which the input names with `aria-describedby`, after its
  help text (`FieldHelp.DescribedBy`, § Form system). While the refusal is predicted the input also carries
  `aria-invalid="true"` and `.input-validation-error`; a warning alone marks nothing, since what it warns of is
  accepted. It is a hint: the server's refusal stays the rule. A refusal the page did not predict counts the same
  (T263): while a refusal on show names the field, the `.field-warning` is left out, since the page's start date was
  missing or out of date and the alert says why the date was not accepted.

- **An action's outcome on a record page (2026-09-29, T342, flow 03; R3-Spec § 1).** Four kinds, each in one place:
  - **The result** is an `ActionResult` at the head of the page body, `role="status"` on its success alert, and it takes
    the focus after every move. Its first sentence is the move's result, in bold (`ActivityActionDto.ResultSentence`:
    "Submitted. It is now Requested.", "Logged.", "Cancelled."); the second, when there is one, says whose inbox it is
    in ("It is in Fatima Khumalo's Activity inbox.", "It is in nobody's inbox until you submit it."). After a move made
    as someone other than the author (by an arm of its rule that is not the author's,
    `ActivityActionDto.AdmitsOtherThanAuthor`, T351: a creator who completes as the named assessor too), the second says
    what is left for the reader instead ("1 more waits for you.", "Nothing else waits for you."), and the way on follows
    the result, outside it (T350, R3, § Page-level patterns "Record page with a workflow"). A result handed over from
    another page (Log an activity's filing) arrives with the page and wins over `FocusOnNavigate`'s h1: `FocusOnLoad`
    (the T265 pattern; A2).
  - **A refusal that names fields** is one summary, the `RefusalSummary` component (Components/Shared/Activities), the
    same on Log an activity, on the activity page and in its note panel: `id="refusal-summary"` (the note panel's
    `note-summary`), `class="validation-summary-errors error-summary"` (the danger summary of § Validation),
    `role="alert"`, `tabindex="-1"`. A bold title says what did not happen and what state the record is still in, a line
    says what to do (`RefusalWords`: "Not submitted. It is still a draft." · "Fix the 2 fields below and submit again.";
    "Not saved. It is still a draft."; "Saved as a draft, but not submitted." for the submit refused straight after the
    create; on Log an activity "Nothing was saved." · "Everything you typed is kept below."), and then one line a field,
    in the refusal's own words, each a link to the field's input (`#<field>-in`, never its wrapper; C8). The href is only
    for a page with no circuit: `<base href="/">` resolves a bare fragment against the site's root, so Blazor would
    navigate to Home and lose what was typed. Pressed, a link moves the focus to its target by script
    (`@onclick:preventDefault`, `PageFocus.FocusByIdAsync`, wombat.js's `wombat.focusById`) and navigates nowhere; every
    target can take the focus (§ Form system; the build review's A1, A2). The lines are
    cut from the server's refusal at each field's label by `FieldRefusals.Split`, never from a notice's own sentence; a
    refusal handed over from Log an activity travels as `ActivityNotice.Refusal`. It takes the focus once drawn
    (`FocusAsync`), and on arrival also by `autofocus` (`AutoFocus`), so it wins over `FocusOnNavigate`'s h1. Each field
    it names shows its own part under its control (`RefusalMessage`, id `<key>-msg`), the invalid border and stripe and
    `aria-invalid="true"`, and names its message, then the summary, with `aria-describedby` (§ Form system).
  - **A refusal that names no field** is a danger `Alert` above the page's cards; the focus stays on the button pressed
    (§ Button system).
  - **A refusal of a move's note** is the same summary inside the note panel (`id="note-summary"`, "Not declined." and
    a line linked to `#note-in`), with the field's message under the note and the note kept as typed (A6).
- **"Unavailable" is one page for a record that does not exist and one the reader may not open** (T101, C7): h1
  "Activity unavailable", `.detail-card--empty` "This activity does not exist, or you cannot open it." and a way on ("Go
  to My activities"). It never says which. Export portfolio's is "Portfolio unavailable", "This portfolio does not exist,
  or you cannot export it." and Go to Home, drawn as Page not found so nothing is lit (T379, flow 13, Q19, S2; § Form page's
  Export portfolio). The trainee profile's is "Profile unavailable", "This trainee profile does not exist, or you cannot
  open it." and Go to Trainees (T379, flow 13, S4): its read answers null for an unknown id and for another institution's
  profile alike.
  A data rights request's is "Request unavailable", "This data rights request does not exist, or you cannot open it." and
  Go to Data rights requests (2026-10-30, T387, flow 14, Q13, Q17, S14), for a null read only (an unknown id and another
  institution's alike); a read that throws is the load error. It draws in the request page's own place, so the menu
  lights Data rights requests and the trail ends "Request unavailable".
  An EPA's is "EPA unavailable", "This EPA does not exist, or you cannot open it." and Go to EPAs (2026-11-02, T392, flow
  15, Q2, Q19): `GetEpaByIdQuery` and `GetEpaPageQuery` read by the EPA list's rule (the national EPAs of the disciplines
  the institution has actively adopted, and its own; the College's for a College admin; every one for the Administrator),
  so the Demo College's EPA-001 typed by Kgosi Kgari's admin is Unavailable, never a form. A read that throws is the load
  error ("Could not load this EPA. …", titled "EPA", T7). A national EPA they read opens as its record (`.user-page`,
  "About this EPA" as a `dl.detail-list`, Description, Required knowledge and skills; subtitle "‹College› · ‹discipline› ·
  Set by the College, so read only here"), with no form, no Save and no Deactivate…; an EPA the caller may change
  (`EpaDto.MayChange`, `UpdateEpa`'s rule) opens as its form, titled by `EpaOptionLabel` with its code as the crumb.
  A curriculum's is "Curriculum unavailable", "This curriculum does not exist, or you cannot open it." and Go to Curricula;
  an item's is "Item unavailable", "This curriculum item does not exist, or you cannot change it." and "Go to Items of
  ‹curriculum (version)›" (2026-11-02, T392, flow 15, Q19, R2-B15, B16; `CurriculumItemsWords`). Both draw in the route's
  own place, the items list's or the item page's, straight under Curricula in the trail, for a null read (an unknown id and
  one out of the caller's scope alike); a read that throws is the load error ("Could not load this curriculum item. …",
  titled "Curriculum item"). The add address (`/items/new`) on a version the caller's institution has superseded is not
  Unavailable: it is "Cannot add an item" over F6's line, "Your institution has superseded this version, so no item is
  added to it. Its own items stay for the registrars still on it.", with the same Go to Items of …, its trail through the
  items list (build review P3). An add the command refuses because the version was superseded meanwhile says
  `CurriculumVersionSupersededException`'s sentence at the form's top, focused (C2).
  A College's tree, a speciality and a sub-speciality (2026-11-05, T394, flow 16, Q7, N2; `CollegeTreeWords`): "College
  unavailable", "This College does not exist, or you cannot open it."; "Speciality unavailable", "This speciality does not
  exist, or you cannot open it."; "Sub-speciality unavailable", "This sub-speciality does not exist, or you cannot open
  it."; each with Go to Specialities for the College admin and Go to Colleges for the Administrator. The tree and Create
  speciality read `GetCollegeTreeQuery`, null for an unknown College and another College's alike; a speciality's record
  is Speciality unavailable when the tree does not hold it; Create sub-speciality on an unknown or another College's
  speciality is Speciality unavailable, as is the old Sub-specialities address, which otherwise sends to the tree's
  section (`CatalogueLinks.CollegeTreeAt`); a sub-speciality its speciality does not hold is Sub-speciality unavailable.
  Never an empty list offering Create. A read that throws is the load error ("Could not load the specialities. …",
  "Could not load this speciality. …", titled by the kind's word while read or failed).
  An institution's (2026-11-11, T400, flow 18, Q17, T10; `InstitutionWords`): "Institution unavailable", "This institution
  does not exist, or you cannot open it.", for both roles that open the record, in place of Page not found: Go to
  Institutions for the Administrator, Go to Home for an institution's administrator, whose trail has no Institutions
  crumb ("Home › Institution unavailable", 1.23).
  An audit entry's is "Audit entry unavailable", "This audit entry does not exist, or you cannot open it." and Go to
  Audit log (2026-11-11, T400, flow 18, lane C; T4, R2-E08), for a null read (an unknown id, a row of another institution
  and a row with none, for an institution's administrator, alike, T101); its link and its trail return to the rows the
  entry was opened from. A read that throws is the load error ("Could not load this audit entry. …", titled "Audit entry").
  **Every Unavailable is drawn one way, and its last crumb is its h1** (T394, fix pass S3, S4): a `.detail-card
  .detail-card--empty` holding `div.state-panel-copy` with the sentence, then `div.form-actions` with the one primary link,
  no icon (flow 15's markup, now also the tree's, a speciality's, a sub-speciality's and the old sub-specialities
  address's). The trail ends at the h1 ("Home › Colleges › College unavailable"), not at the parent as the boards (R2-A18a,
  B13, C17, D15) drew it: `PageHeader`'s current crumb is the h1, as flow 14's "Request unavailable" is, so a screen reader
  never hears a page named "Colleges" under an h1 "College unavailable".
- **A data rights request's standing notices and results** (2026-10-30, T387, flow 14, K01, D09, D15, D20): the erased
  requester's "This person's personal data was erased on ‹day›…" line is an `Alert Kind="info" Role=""` at the page's
  top, standing content and no live region; the own-request line ("You cannot decide your own request: …") and the
  withdrawn line are plain `p`s in Request. Every result names the requester by the live name (the pseudonym once
  erased), never the stored name: "Request approved. Nomsa Mahlangu is emailed. …" (F1).
- **A record page's load error** follows Home's: h1 "Activity", a `StatePanel` with `OnRetry`, "Could not load this
  activity. Nothing has changed. Try again, or come back in a few minutes." The exception goes to the log.

## Skeleton loaders

```css
.skeleton {
  background: linear-gradient(90deg, var(--hover-bg), var(--border-color), var(--hover-bg));
  background-size: 200% 100%;
  animation: skeleton-pulse 1.2s ease-in-out infinite;
  border-radius: var(--radius-sm);
  min-height: 1rem;
}

@media (prefers-reduced-motion: reduce) {
  .skeleton { animation: none; background: var(--header-bg); }
}

@keyframes skeleton-pulse {
  0%   { background-position: 200% 0; }
  100% { background-position: -200% 0; }
}
```

`Skeleton.razor` renders `<div class="skeleton" style="width:@Width;height:@Height">`. Dashboards and list pages render a handful of skeletons while `IScopedSender.Send(...)` resolves. The viewport should not shift when real data lands.

**Reduced motion** (2026-09-27, T335, flow 01; the round-2 review, S17): with the reader's "reduce motion" setting the
skeleton does not pulse; it is a still `--header-bg` block, the same size (§ Accessibility).

## Badges

> **Amended 2026-09-27, T335, flow 01:** five tints, body text on each and the tint's colour on the edge (T322); a pill
> keeps its shape in a flex row (T328).
>
> **Amended 2026-10-27, T379, flow 13 (F10):** a programme's end. Completed is green (`.badge-completed`); Withdrawn
> (the closed list) and Inactive (the ended profile's Status) are grey under their own name (`.badge-withdrawn`, the
> neutral tint), never `.badge-draft`, whose class says draft; Active is a plain word everywhere in the summary.
> `BadgeFor.ProgrammeOutcome(completed)` names both.

```css
.badge           /* inline-flex pill: 0.75rem / 600, line height 1.5, padding 1px 10px, --radius-pill, 1px edge,
                    --text-color words, white-space nowrap; flex: none and align-self: center in a flex row */
.badge-draft     /* neutral: --header-bg ground, --input-border edge */
.badge-submitted /* info: --info-bg ground, --secondary-color edge */
.badge-accepted  /* warning: --warning-bg ground, --warning-color edge */
.badge-completed /* success: --success-bg ground, --success-color edge */
.badge-declined  /* danger: --danger-bg ground, --danger-color edge */
.badge-overdue   /* warning: --warning-bg ground, --warning-color edge; "Overdue" beside a state's badge (T350) */
.badge-withdrawn /* neutral: as .badge-draft, under its own name; a programme ended without completing it (T379) */
```

- **A badge's words are body text on its tint**, 11.2:1 or more (T322). Until 2026-09-27 a state badge was its state's
  colour on its own tint: Completed 2.55:1, Accepted 2.42:1, Declined 3.57:1. T166's standing badges had already taken
  body text for that reason; now every badge does, and a standing badge is the state badge of its tint.
- **A pill keeps its shape in a flex row** (T328). On the dashboards' Recent decisions (Recent activities until T355), a badge
  beside a link that wrapped took the row's height, a tall pill: a flex item stretches by default. `align-self: center`
  and `flex: none` keep it one line tall and its own width, and `white-space: nowrap` keeps its words on one line.

Used on activity state indicators in dashboard list cards and activity tables. The state picks the class and the text is
its label (T220, T266): `<span class="badge @BadgeFor.ActivityState(item.CurrentState, item.IsFinished)">@item.CurrentStateLabel</span>`
renders `<span class="badge badge-submitted">Awaiting supervisor</span>`.

**One helper names every badge class** (T266): `BadgeFor` (Components/Shared). A page writes
`class="badge @BadgeFor.…(…)"` and never a `badge-` class of its own; `Design/DefinedClassTests` fails on one named
anywhere else (written out, glued to an expression, or interpolated: `$"badge-{key}"`), and holds every value each
`BadgeFor` method can return to app.css; `Design/BadgeForStatusTableTests` pins each status's tint below, one row per
enum member, so a swapped tint or a new status fails. Until T266 eight pages wore `badge-success`, `-danger`,
`-warning`, `-info` and `-primary`, none of them defined, and the dashboards `badge-{state key}`, tinted for five of the
fifteen keys the seeded workflows use.

- `BadgeFor.State(BadgeState)` is the five: `Draft` grey, `Submitted` blue, `Accepted` amber, `Completed` green,
  `Declined` red.
- `BadgeFor.Overdue` is "Overdue" on a waiting activity (T350, flow 04, note 14): amber, drawn **beside** the state's
  badge, never in its place, the two grouped in `.needs-you-badges`. Until T350 the Assessor's Home replaced the state's
  badge with an amber one reading "Overdue", so an overdue row never said what state it waited in.
- `BadgeFor.ActivityState(key, isFinished)` is the dashboards' activity states. Done is green, and done is a terminal
  state of the activity's **pinned** workflow (`ActivityCompletion`, D44), which the dashboard queries send as
  `IsFinished`; never a key's name. `teaching_session` finishes in `accepted`, which on a Mini-CEX is a supervisor's work
  in hand: by the key alone a finished teaching session was amber on the assessor's Recent decisions (T266 review).
  `declined`, `rejected` and `cancelled` are red, even where a version makes them terminal. Of the rest, `submitted` and
  `requested` (waiting on a supervisor) are blue and `accepted` amber. Any other key, a draft or a state an institution's
  own workflow names, is grey: the badge's words, the state's label, say what it is, and grey claims nothing. The trainee's
  inbox holds no finished work, so it passes `false`.
- `AgendaLine`, `DecisionDue`, `MsfCampaign` and `EntrustmentDecision` are the tables in this file (`AgendaElsewhere` went with T431).
- `Appeal` (T366, flow 09): an appeal against a committee review. Open is amber (`badge-accepted`), the tint of a
  review under appeal, waiting on the appeal body; Dismissed and Remitted are both green (`badge-completed`), an appeal
  heard and closed. Neither outcome is a failure (D51); the badge's word says which it was.
- `DataRightsRequest` (2026-10-30, T387, flow 14, Q22): submitted blue; approved amber (`badge-accepted`), since only a
  Rectification stays Approved, in hand until it is completed; completed green; rejected red; withdrawn grey under its own
  name (`badge-withdrawn`, flow 13's F10), never `badge-draft`. Under review is gone (Q8: nothing set it).
  `JobRun`: running amber, succeeded green, failed red. `AuditResult`: done green, failed red.
- `Standing` is the comparison badges below.
- A category or a type (the audit log's category, a data rights request's type) is not a state, so it is not a badge: its
  words stand alone, as on the requester's own data rights page.

A status that is not an activity state is mapped onto these five in C#, never written as `badge-{status}`: app.css
defines no other. The entrustment decisions list did that, and all four of its STAR statuses were untinted pills (T226
review). There, Active is `badge-completed`, Expired `badge-accepted` (the EPA wants deciding again), Revoked
`badge-declined` and Superseded `badge-draft`.

```css
.badge-standing-met    /* success: as .badge-completed (T166) */
.badge-standing-below  /* warning: as .badge-accepted */
.badge-standing-none   /* neutral: as .badge-draft; no decision, or not comparable */
```

A verdict of a level against a target: `EntrustmentStandingPanel`'s "At or above", "Below", "No decision" and "Not
comparable" (T166). The words are the verdict and the tint repeats it. Every badge above is a state; these are the only
ones that are a comparison. They keep their own class names, so a verdict and a state stay apart in the markup, though
since T335 each is painted as the state badge of its tint.

**Entrustment standing** (T166). `Components/Shared/EntrustmentStandingPanel.razor` is the one rendering of
`GetEntrustmentStandingForTraineeQuery`. The committee review page shows it as a full-width card (`.detail-card
.full-width`) after its first pair of cards. The trainee's My progress page shows it as a section with its own `<h2>`,
and says it to "you" (`Self`). It opens with a sentence naming the training year and a `details-list` of two lines:
the year-target counts, and the exit rule counted by exit level with the EPAs short of it named. Then a
table of six columns: EPA, year target, STAR decision, against target, exit level, latest rating.
A level on another ladder, or on an unpinned item, is "Not comparable" with the reason under it, never a verdict. The
panel says the exit rule gates nothing, directly under the rule. Each page loads the panel in its own `try`, so a
failure shows in the panel and never replaces the page.

Since T355 (flow 05, R4) the panel is changed once, for My progress and the committee's review page, and is otherwise the
built panel whole. It stacks below 641px (DataTable's Stack: the EPA a row header, each other cell labelled by its
column; `.clinic-table--stack.clinic-table--index`). Its EPA name links where the page's `EpaHref` says: the trainee's EPA
page on My progress, that EPA's chart on the committee page; with none it is text. Its rating link
(`.standing-rating-link`, "4 · Encounter 2026-09-24") is a 44px block at phone width, with its RatingWords under it, and
every cell's second line (an issue date, a reason, "Reached") is `.standing-rating-meta`. Its dates are ISO ("Issued
2026-10-03", D1); "None" is the empty STAR and rating; a rating on another ladder reads "Independent on O-R Scale". Its
summary is `StandingWords.YearLine`, which Home's My authorisations card says too. A failure is fixed words, never the
exception's text: on My progress "Could not load your standing. …" with Try again under the section's heading,
answering into `#standing-h`; on the committee page, which offers no Try again, "Could not load the trainee's standing.
… Reload the page, …".

What the panel must not claim. On the review page the year is read for the review period's last day once that has
passed (`ReviewPeriodTo`), and the opening sentence says so and that decisions are today's: a review held after its
period judges that period's year, not the next one. On the trainee's own page once their programme has ended, the year is
read for its last day (`ProgrammeEnd`), and the sentence says the programme ended, or was completed, then, in that year,
rather than "you are in" a year the start date would put them in today (T252). A profile ended before Wombat recorded the
day (T209) is read on today, and the sentence says the day was not recorded and the year is counted from the start date
to today, never "you are in" it. A target the curriculum sets no level for (no per-stage map, or a
year past the ones it names) is the exit level standing in, and its cell says "Exit level; no year N level set" rather
than passing it off as Annexure A's. An institution's own EPA is a row, marked under its title, but the exit rule is
the College's and counts only the College's EPAs. For someone else, "nothing to show" does not say "no curriculum":
the same null is what a caller outside the trainee's oversight gets. The exit rule is one sentence built in C#, because
Razor drops a space standing alone before an expression and ran the sentences together.

**The trajectory** (T355, flow 05; Q5, E1, E2, R4; notes 10, 11, 13). `Components/Shared/TrajectoryChart.razor` is the
one rendering of `GetEpaTrajectoryForTraineeQuery`, changed once for the EPA page and the committee's review page.

- **Drawn twice, never scaled.** Both drawings are in the markup, 900px (`.trajectory-chart--wide`) and 322px
  (`--narrow`), each at its own fixed size (`TrajectoryDrawing`, `TrajectoryFrame`). The card, not the viewport, chooses:
  `.trajectory-figure` is a container (`container-type: inline-size`) and `@container (min-width: 900px)` shows the 900
  drawing, the 322 below it, with no script. The EPA page's card holds 900px only from a viewport of about 1254px, so at
  1100 it draws 322. `.trajectory-figure` is also a named, focusable scroll region (`role="region"`, "Rating chart for
  PAED-001", `tabindex="0"`), the floor for a card narrower than 322px.
- **One window on a real time axis**, month ticks, every month named at 900 and every other at 322; every semester 2
  (July to December) banded; each semester named. A window longer than about 14 months (a pre-graduation review's) names
  no month or semester: its axis names quarters at 900 and years at 322, the years stand above the plot where the axis
  names quarters, and no two names in a row overlap (T355, build review G1). The EPA page reads the academic year
  containing today (or the one the programme ended in) and draws a "Today" rule; the committee page reads the review's
  window and draws none (decision D2).
- **The ladder** top to bottom, a gridline through each rung (decorative); the area below the training year's minimum
  shaded (warning-bg, decorative) and edged by a stepped dashed line in warning-color that steps where the training year
  changed; "Minimum 5" ("Min 5" at 322) and "Exit 5" in text-color, never in warning-color; the exit level a 2.5px
  primary-color line; a rating on another scale a hollow ring in its own lane under the rungs ("Other scale"), left out of
  the line. Points closer than a dot are set a dot apart, in date order, and a run is set back from the plot's right
  edge; a minimum step off the drawn ladder draws no minimum (R5, R6). No minimum before the programme starts (R2).
  Rungs and months 13px (12px at 322), nothing under 12px.
- **The key** ("How to read the chart") names each mark; **the table is always visible** (`table.trajectory-table`,
  stacked below 641px, its caption "The ratings, oldest first"): Encounter as each row's header, Rating ("Independent on
  O-R Scale" for another ladder), Against the minimum then (computed live with the comparer credit uses, at the training
  year of each encounter, E2, and by the activity's pinned credit directive: none where it names no minimum, R3), Activity linked by its row name, Assessor. The SVG is named for what it adds ("Chart of the
  3 ratings in the table below."). Multi-source feedback is never plotted; where the page has MSF beside the EPA the card
  says "Multi-source feedback is not plotted."
- **The heading's level is the page's** (`HeadingLevel`): h2 "Rating trajectory" on the EPA page, with the paused mark;
  on the committee page each EPA's name, one level below its section's h3, the summary naming the trainee and the
  review's window ("Lerato Molefe · 3 ratings in the review window, 2026-01-01 to 2026-12-31, from …"). Each card is
  `id="trajectory-<EpaId>"` and its heading `trajectory-<EpaId>-h`, which the standing panel's EPA names link to on the
  committee page (the heading, so the summary is in view; the section spans the details grid, `full-width`).

**Multi-source feedback coverage** (T168). `Components/Shared/MsfCoveragePanel.razor` renders
`GetMsfCoverageForTraineeQuery` on the committee review page. It is a full-width card directly after the standing card,
wherever that sits, so the pair of cards below keeps its pair. It has three parts:

- An opening built as one C# string. It says what covered means, that MSF counts towards no target, and that it is read
  live beside a frozen snapshot, in the review's own terms: on a Scheduled review, that nothing is frozen yet; in
  progress, that a campaign released since Start is not in the snapshot; once decided (or a formative review closed),
  that the card may differ from what the panel saw. Only when the review period starts or ends inside a semester does
  it add that a semester is read whole.
- A `details-list` giving each semester's "n of m EPAs covered".
- A `.clinic-table--compact` with each EPA as a row header (`th scope="row"`) and one column per semester. A cell says
  "Covered", with the campaign and the day it closed, or "None released" in muted text ("None released yet" while the
  semester runs).

It takes no badge and no warning tint. Coverage is not a verdict against a target, and there is no shortfall to show
until Annexure B's cadence is confirmed. The trainee's My progress page says the same thing as one line per quota card,
newest semester first, and gives this semester's count in the "This period" card. Both pages use the words
`MsfCoverageText` builds. Every sentence says a released campaign *covering* the EPA closed in the semester, never a
campaign "about" it (D9). An uncovered semester that has ended is never worded as final ("…that closed in the semester
has been released"): a campaign is placed by the day it closed, so one closed in June and released in July covers
semester 1 only from its release.

**My progress once the programme has ended** (T252). A trainee with no current programme, completed or withdrawn, sees
the one they ended on, read as on its last day, never "No curriculum items assigned yet". The page opens with an
`<Alert Kind="info">` (standing content, so no role) saying that the programme ended and on which day, "You completed
your programme on …" or "Your programme ended on …", that the page is their record and read-only, and D49's rule, as the
PDF states it. The "This period" card becomes "Your programme": started, completed or ended, and the training year it
ended in. Each quota card keeps its heading and target line, and lists every period in a `details-list`, newest first,
from the one it ended in back to the start: "Semester 2, 2026: no target (your programme ended part-way through) · 1
recorded", "Semester 1, 2026: 3 of 3, met; 2 at the minimum level when observed". A period not yet closed by today
(`QuotaWindowDto.HasClosedBy`, through 31 December for semester 2, D40, T429) is "2 of 3 so far", or "3 of 3 so far, met",
never "more by": nothing is owed. There is no bar and no D14 alert. The period lines are the
portfolio PDF's (`PeriodLine`, which reads the same closing rule), in the page's "your", and each card keeps its MSF
line; a coverage read that fails says so above the cards, as on the running view. The opening sentence ("You completed
your programme on …") is `QuotaText.ProgrammeEnded`, which the standing panel and the trainee dashboard's Curriculum
targets card also use; that card says the programme ended and points here.

A closed record reads **the list the programme ended with** (T312), kept on the profile when Mark complete, Deactivate
or an erasure recorded the end (`TraineeProfile.EndedCurriculumJson`, `ProgrammeItems`): each item in force for the
trainee at the close of the last day (an EPA paused during it is left off), the College's and their institution's, with
its target then. The cards, the EPA pages and their trajectory charts, the standing, the MSF lines, the completed card's
count line and the portfolio's per-EPA section all read it, never the catalogue as it stands, so nothing
the catalogue does after the end rewrites the record: an item added since (an institution's own KGK-001) gets no card
and no shortfall, a changed target is not read, and an EPA paused since keeps its card and its periods, headed "PAED-012
(no longer in use)" (the code a link, the mark a muted `span.paused-mark` after it, as `EpaLabel` marks it, T255) and
counted in the standing and the exit rule as it stood. Codes and titles are the ones the list ended with (T436), so a
retitle after the end, as Step 6.14's, does not reach the record or its portfolio; a running programme reads them live.
T158's rule, that a paused EPA leaves the progress pages, is a running programme's. On the EPA page of an ended record,
such an EPA has no "credited if it is restored" alert (`ProgressWords.PausedRow` is a running programme's: nothing
after the last day credits), lists its periods in the ended lines, and its Entrustment panel is the standing's, as for
any EPA. The standing reads an ended programme's STARs as the programme left them: those in force on the last day, and
any the committee issued for it after (at a review of this trainee whose period began by the last day and not before
the programme; the operator's decision, 2026-10-27). A STAR that expired, was revoked or was superseded since still
counts. The panel's opening says so, on their page and on a committee's review page alike ("STAR decisions are shown as
the programme left them, and ratings as they stand today"). A curriculum item on such a list cannot be removed, nor its
pinned scale deleted or the rung its minima name taken off the scale.

**The programme's MSF coverage** (T210, `/msf/coverage`, Coordinator and Administrator, as the campaign pages;
rewritten 2026-10-15, T369, flow 10, boards R3-V1 to V5). Its header is "MSF coverage" with the subtitle "How many of
each programme's trainees a released multi-source feedback campaign covered, per EPA and semester. Coverage is not a
target." and no action: "Back to campaigns" went, since the trail (Home › MSF campaigns › MSF coverage) does that. Per
programme, EPA and semester, how many of the programme's trainees were covered: "1 of 3 trainees covered". A programme
is a curriculum as one institution follows it (`MsfProgrammeCoverageText.ProgrammeName`, "Paediatric EPA Curriculum 11.1
at Demo Institution"), so an Administrator sees one per institution. The trainees are those the caller may read about
(`TraineeScopeResolver.ReadableAsync`, the set form of T113's ladder) who are on the programme now: current trainees
(`TraineeScopeResolver.WhichAreCurrentAsync`, T238), an active profile on an account that still holds Trainee and that
an administrator has not locked (T268), so an erased trainee's pseudonym, a profile that outlived its Trainee role and a
locked trainee are not counted. The semesters are today's and the one before, as on the trainee's progress page. Each
trainee is counted from their own card: the counts are read by `MsfSemesterCoverage`, the one rule
`GetMsfCoverageForTraineeQuery` reads too. The page holds:

- A `.muted` opening (`#msf-coverage-intro`, one C# string): what covered means in D9's words, that each trainee is
  counted from their own progress page, that MSF counts towards no target so an uncovered trainee is no shortfall, that a
  trainee counts in a semester once their programme has started by its last day, and that an ended semester can still
  gain a campaign released later.
- The page's column is `.msf-page` (24px between its sections). One `section.detail-card.coverage-programme` a programme,
  `aria-labelledby` its `<h2>`. A `ul.coverage-windows` gives each semester's trainees, the semester's name bold ("**Semester
  1, 2026:** 3 trainees, whose programme had started by 30 June 2026"). Then two tables, each under an `<h3>` ("By EPA", "By
  trainee"), each in a `.table-container` that is `tabindex="0"` and `role="region"`, as the decisions-due summary is,
  since neither holds anything focusable. Its `aria-labelledby` names its `<h3>` and then the programme's `<h2>`, so that
  where several programmes render (an Administrator's view, or an institution running two curricula) each region is
  named for whose it is ("By EPA Paediatric EPA Curriculum 11.1 at Demo Institution"), not one of several "By EPA"s.
  Both are `.clinic-table--compact.coverage-table` with a row header per row and a column per semester; a cell keeps
  its figure on one line, so a grid scrolls inside its region at 390px rather than the page (S13).
  - **By EPA**: "n of m trainees covered", bold by `td.is-covered` when n is above 0 and plain when it is 0 (V1); "No
    trainee had started" where
    m is 0, never "0 of 0". An institution's own EPA is marked under its title, as on the trainee's grid.
  - **By trainee**: "6 of 15 EPAs covered", the trainee's own count for the semester (for the current one, the count
    their My progress "This period" line gives), or "Not started"; bold by `td.is-covered` when above 0.
- Like the trainee's grid it takes no badge, no warning tint and no bar: nothing here is a verdict against a target.
- Someone who holds Trainee (T185's rung) reads no other trainee's record: the page opens with a standing `Alert`
  (`Kind="warning"`, `Role=""`, `#msf-coverage-trainee`) saying so and that their own coverage is on My progress, and asks
  for nothing. Nobody to show is the `StatePanel`'s empty card ("No trainees to show"). Loading is a status line ("Loading
  MSF coverage.") and skeletons; a failed read is fixed words, "Could not load MSF coverage. Nothing has changed. Try
  again, or come back in a few minutes.", with Try again (T329), never the exception's text, which goes to the log.

**The MSF campaign page** (T217; rebuilt by T369, flow 10, K1–K22, `/msf/campaigns/{id}`). It shows the campaign as it
is now and offers only what its state allows, and it is read again after every action on the page, refused or not: a
refusal is likeliest because the campaign changed elsewhere. The create form is its own page, New MSF campaign
(`NewCampaign.razor`, `/msf/campaigns/new`, below); a campaign that exists already has its questionnaire, and its page
reads no template and no trainee list (T225, T248 review). Its h1 and tab are "MSF campaign for Lerato Molefe" (§ The
title rule), "MSF campaign" while it is read or when the read failed, and "Campaign unavailable" for an id that names no
campaign this caller runs (T113): that card says "The selected campaign could not be loaded." with "Go to MSF campaigns"
(K16). The subtitle carries the rest: "Default MSF · Multi-source feedback · 2026-10-14 to 2026-10-28". Everything sits in
the page column (`.msf-page`, 24px between sections), which holds the page's two `ConfirmDialog`s (M10, § Button
system). The column's margin reset cancels only the element defaults (a nested `p` or `h2` at (0,0,1)) and `.alert`'s
margin (0,1,0), never a class's: `.list-section-title`, `.msf-card-title` and `.section-title` keep their bottom margins
inside it (build review D1; `StylesheetRuleTests.ATitleInsideTheMsfPage_KeepsItsBottomMargin`). Loading shows the header at once and skeleton cards, said once ("Loading the campaign."), and no action until
the read is in (K17); a failed read is a fixed sentence with Try again, its cause in the log, never the exception's text
(K18, T329). In order:

- **The status card** (F7): a `.detail-card.status-card` on the activity page's stripes, by class only (M8):
  `.detail-card--emphasis` on Draft, Closed and Under review (the coordinator's move), `.activity-status--others` while
  Open (the respondents'), `--done` Released, `--declined` Withdrawn. Its head is the state's badge
  (`BadgeFor.MsfCampaign`) and the state's sentence as the card's `h2.status-line` (`MsfCampaignText.StatusLine`): "Add
  invitees, then open the campaign to send anonymous response links."; "8 of 9 invitees have responded." while open
  (singular where it counts one, T270); "Closed to responses, and every respondent's email address has been removed.";
  "The report has been released to the trainee."; and the withdrawn sentence. Under it, `.status-note`, what comes next:
  an open campaign names its respondents' last day and says Close campaign is on its report, saying each respondent "is
  emailed" a link, never "has been emailed" (T251); one closed and under review says it is released on its report, and
  "If it should never be released, withdraw it here." A campaign whose trainee's programme has ended (open, closed or
  under review) says so as standing content (`Alert` warning, `Role=""`, `#msf-programme-ended`,
  `MsfCampaignText.ProgrammeEnded`, K14): a release still records the evidence, but the trainee can no longer read it.
- **The invitees, counted by respondent group, never listed once the campaign has opened** (T217). A `.clinic-table
  .count-table`, never stacked (two or three narrow columns fit 358px, S13) and with no `.shadow` inside the card, whose
  caption carries the eye-off icon and what the page never shows (`.anon-caption`, `MsfCampaignText.CountsCaption`): a row
  header per group by its label, Invited, then Responded only once the campaign has opened (`HasOpened`, T270: a draft, and
  a draft withdrawn, have no responses), and "All groups" in its `tfoot`, even under one group (K15). Counts are `.num`
  (right-aligned, tabular figures). On a draft it sits in a `.count-box` with no heading; once opened the box has an
  `h3` "Invitees by respondent group". Not a row per invitee, even without its address: the coordinator added the rows
  and knows which is whom, so a responded mark on one row names the author of the comment that has just appeared on the
  report. A count adds little to the report, which shows the total and a card for each group that clears the threshold;
  until release it does add the exact count of a group below it, which names nobody (T217 review). A draft that invites
  nobody says "Nobody has been invited yet." and when the page stops listing anyone; a campaign withdrawn before anyone
  was invited, "Nobody was invited."
- **The Links part, while open** (T251; K6–K8, K22), beside the counts in a `.status-split`: an `h3` "Links", then links
  not delivered as a `warning` `Alert` (`#msf-links-not-delivered`, `Role=""`, standing content until they are resent)
  with "Resend 2 links" inside it (`#msf-resend-links`, `.alert-row`); a resend's result or refusal under it
  (`#msf-links-result`); links still being sent as an `info` `Alert` (`#msf-links-being-sent`) saying to reload; and,
  wherever a link was not delivered or resent, "A link nothing was heard of for an hour counts as not delivered." A number,
  never a row or an address. Nothing is drawn when every link was sent and nothing was resent, and nothing in any other
  state.
- **The actions** (`.status-actions`, over a rule): a draft has Open campaign (primary, mail icon) and Withdraw campaign…;
  an open campaign "View report" (where it is closed) and Withdraw campaign…; one closed and under review "Review and
  release" and Withdraw campaign…; a released one "View report"; a withdrawn one has no row. Withdraw is where the
  campaign list offers it (T206): on every campaign not yet released (`MsfCampaignRules.IsWithdrawable`). Beside a draft's
  Open, "Opening emails each of the 9 invitees a link to respond, with 2026-10-28 as their last day." Open is unavailable
  (`aria-disabled`, no handler, its reason in a `.move-reasons` item it names) on a draft that invites nobody ("Open
  campaign: add at least one invitee first. …", T225) and on one whose trainee is not current ("Open campaign: Pieter du
  Plessis is no longer in a programme. Withdraw this campaign.", K13; T270, T284).
- **A draft's addresses** (T247; T270), a card of its own, `h2` "Addresses invited", with a line saying they are listed
  only while the campaign is a draft: the add form, then "9 addresses" (`h3`) over a list (`ul.invitee-rows`), each item
  the address typed over its group (`.invitee-address`, `.invitee-group`; a learner's "Learner · Teaching context: Ward
  round") with Remove… beside it, named "Remove peer-1@example.test (Peer doctor)". A list, not a table, so nothing
  scrolls sideways at 390. This is not the row per invitee the counts refuse to be: a draft's invitees hold no working
  link and have given no response. It shows the addresses to whoever runs the campaign, which is accepted (T247 review).
  Once the campaign opens the card is gone.
- **The add form** (`.add-form`, `novalidate`; S4): `h3` "Add an invitee", "* marks a field you must fill in.", then
  Respondent email (`type="email"`, the required mark, `aria-required`), Respondent group (no mark: it always holds a
  value; the groups the questionnaire accepts in the enum's order, Peer doctor chosen, M2) or, on learner feedback,
  Teaching context (required, and a line saying every invitee is a Learner), and Add invitee: one row
  (`.add-invitee`), stacked at 900px and below (S14). Added, the result is "Invitee added." alone (F11), the address is
  cleared and takes the focus, named by the result, and the group and the context are kept for the next. A blank or
  malformed address ("Enter the respondent's email address.", "Enter a valid email address, for example
  name@example.org.", `MsfRespondentAddress`, the command's own rule) and an address already invited are refused under the
  field (`.validation-message`, `aria-invalid`), the address kept and the focus in it (K5–K5c). On a draft whose trainee is
  not current the address and the group are natively disabled and Add invitee is unavailable with its reason (K13): nothing
  can be sent.
- **About this campaign** (`.msf-facts`, a details list in columns): Trainee, with their training year while current
  ("Lerato Molefe, training year 4"); Template, with its kind; Thresholds ("5 responses; 3 in a respondent group; 2
  respondent groups reporting", and on learner feedback that its groups-reporting minimum is fixed at 1, M4); Closed to
  responses, the South African day; Evidence across the row ("Evidence for PAED-010 and PAED-012", or "for 15 EPAs"), each
  EPA on a line of its own (`.epa-lines`).
- **Results and refusals** (BRIEF § 6 A5). A result whose button is gone is at the top of the column, in the page's
  `ActionResult`, which takes the focus once the action has answered: an open ("Campaign opened; links are being sent.",
  never that they arrived, T251), a withdraw, and a refusal of an action on a campaign that changed elsewhere ("Not
  added. …", "Not removed. …"). A refusal whose button stays is a danger `Alert` beside it, its first words what did not
  happen: "Not opened. …" before Open, where the focus stays for the retry a failed send asks for (K20, T184); "Not
  withdrawn. …" there too, above the actions (build review D7), the focus back on Withdraw campaign… once the dialog has
  closed (K21); "Not resent. …"
  under the warning, the focus left on Resend (K22). A remove's result, done or refused, is above the rows, focused (K4).
  A handler's own refusal shows in its words; any other failure is "Something went wrong. Nothing has changed. Try again,
  or come back in a few minutes." and goes to the log (T329). No action is natively disabled (T234): while one is in
  flight its button says so with `aria-disabled` ("Opening campaign…", "Resending links…") and a second press of any
  sends nothing.
- **Withdraw and Remove confirm first** (§ Button system): one `ConfirmDialog` each, Withdraw's "Keep the campaign" /
  "Withdraw campaign", Remove's "Keep the invitee" / "Remove invitee", worded as the list's (`MsfCampaignText`). For a
  campaign closed and under review the dialog and the result say its report will never be released and do not mention
  links or addresses, which closing already removed (T199). The command is sent the state the dialog was worded by
  (`WithdrawMsfCampaignCommand.ConfirmedState`) and refuses a withdraw confirmed for a draft or open campaign once it has
  closed (T199 review); the page is read again, so the next dialog asks in the closed campaign's words.

**New MSF campaign** (T369, flow 10, C1–C8, `/msf/campaigns/new`; `NavOwners`: MSF campaigns for the Coordinator). Its h1
and tab are "New MSF campaign", its subtitle what a campaign is and that creating it makes a draft that emails nobody.
"* marks a field you must fill in." stands above four `.form-container` cards in a 52rem column (`.msf-form-column`; the
form's own three `.msf-form-cards`, 24px apart, T369 step 8),
each titled by an `h2.msf-card-title`, some with a muted line (`small`):

- **Questionnaire**: the Template select (each template with its kind, its questions under it as help), which joins the
  campaign's form by `form="campaign-form"`; the first template is chosen, so a create needs no pick where there is one
  (3.35). Under it the fold, `details.template-fold` "Write a new questionnaire", outside the campaign's form (S5): Kind
  (radios), Template name, Scale question and Comment question, and Add template, a `type="button"` with its own handler.
  The fold is open while no template exists (C1), when the select reads "No template yet" and is natively disabled (the
  one exception to `aria-disabled` on these forms: a select whose one option is a placeholder offers nothing to choose or
  to explain; build review D5), and Create
  campaign is unavailable ("Create campaign: write a questionnaire first.") and is no submit. Added, "Template created.
  Default MSF is chosen as this campaign's template." takes the focus and the fold closes (C2).
- **Trainee and window**: Trainee ("Current trainees you can run a campaign for.", `ListMsfCampaignSubjectsQuery`),
  Opens on, today on the South African calendar ("Today, on the South African calendar.", T325), and Closes on, two weeks
  later.
- **Thresholds**: Minimum responses, Minimum responses in a respondent group ("At least 3 for multi-source feedback.",
  F2: refused below 3 for either kind, "Enter a number from 3 to 100."), and Minimum respondent groups reporting
  (unavailable at 1 on learner feedback, with its help, M4).
- **Evidence**: `fieldset.form-group.choice-row.choice-group` (S12), its legend "Evidence for these EPAs" with the
  mark and the hidden "required", its help, "2 of 15 ticked" (a `role="status"` line), and the boxes in two columns
  (`.epa-checks`); then Cancel and Create campaign.

A refused create is the refusal summary (M9; § Alerts): `div.validation-summary-errors.error-summary`, `role="alert"`,
`tabindex="-1"`, "**Not created.** Fix the field below and create the campaign again.", each line a link that moves the
focus to its field by `PageFocus.FocusByIdAsync` (the EPA group's to its first box, never the legend), and the summary takes
the focus. A field's own message is under it (`.validation-message`, `aria-invalid`, named by `aria-describedby` after its
help); the EPA group shows its invalid stripe (`.choice-group.is-invalid`). A handler's refusal is the summary's text. The
templates and the trainees are read in a try (T329): a failure is the load error with Try again, the circuit stays up (C6).

Nobody runs a campaign about themselves, and nobody who holds Trainee runs one at all (T224, T185's trainee rung;
`MsfCampaignRules.IsKeptFromCampaignsAbout`). The create form's Trainee picker never offers the caller. It offers
exactly the trainees the create accepts (`ListMsfCampaignSubjectsQuery`, T238): the current trainees at the caller's
institution, each once, by the rule committee scheduling reads (an active profile on an account that still holds Trainee
and that an administrator has not locked, T268). So it offers no graduate, no trainee who has withdrawn or moved away,
no profile that outlived its Trainee role, no trainee whose account an administrator has locked, and no erased trainee's
pseudonym, and a crafted create for any of them is refused before anything is written, in the words a trainee elsewhere
gets (an Administrator is told "…only be run for a trainee in a programme now…"). Adding an invitee to a draft and
opening it are new work too, so each asks the same of the campaign's trainee (`MsfCampaignRules.EnsureCampaignTakesNewWorkAsync`,
T284): once the trainee is no longer current, Add invitee and Open campaign are refused, after the scope check and before
anything is written or mailed, with the "…only be run for a trainee in a programme now…" refusal, said plainly to a
coordinator too since they already know whom the campaign is about. A draft about them can still lose an invitee or be
withdrawn. A campaign already open stays one its coordinator can resend, close, release or withdraw after its trainee's
programme ends, and its respondents are still reminded. The picker and the create ask one
predicate (`MsfCampaignRules.MayStartCampaignAbout`, T248), and the page lists no trainee on a campaign's own page,
which has no create form. The campaign page answers a campaign about the caller as it answers an id that names nothing
(its "Campaign unavailable" card), the campaign list leaves those campaigns out, and the report is theirs only as the
released trainee's copy, on their own page (T269, below).

Someone who holds Trainee is told so, whatever role brought them there (`MsfCampaignRules.RunsNoCampaigns`; § A row
the caller cannot change). The campaign list and the campaign page open with a standing `Alert` (`Kind="warning"`,
`Role=""`, `#msf-runs-no-campaigns`) in the words a create refusal gives (`MsfCampaignRules.TraineeRunsNoCampaigns`).
The list then offers no "New campaign" and no empty card, and asks for nothing. New MSF campaign shows them no form and
lists no trainee; on a campaign's own page the alert sits above its "Campaign unavailable" card. New MSF campaign shows
them no Questionnaire card either, and reads no template list: creating a template is running campaigns, and the
template command refuses them in the alert's words (`MsfCampaignRules.EnsureRunsCampaigns`, T248; until then the card
stayed, since a template is about no trainee, and the command took no caller to refuse). A Coordinator at no
institution (an Administrator can add the role to such an account) runs no campaign either
(`MsfCampaignRules.RunsCampaigns`): the campaign page gives them the same standing alert in the words the create and
template commands refuse them in (`MsfCampaignRules.RunsCampaignsRoles`), and neither form (T248 review). The MSF
campaigns nav link stays, as Committee reviews and Decisions due stay for the same people (T185); the page it opens
now says why nothing is there. (T224 review)

**The invitations list** (T283; T373, flow 11, boards R3-L01–L17; `/admin/invitations`). The list is the page, in
`.inv-page`: `PageHeader` "Invitations", "Invitations not yet used, with the state of each one's email.", its action
"Invite a person" (`user-plus`) to `OnboardingLinks.InviteAPerson` once the list has loaded (none while it loads, after a
failed read, or with the T290 note, which is all a Trainee-holding admin sees: nothing is read for them, M1). Two sections,
each `section.list-section` with an h2 `.list-section-title` and its `.inv-count` ("4 active", "1 expired"): Active
invitations, then Expired, not used, only when it has rows. Each is a `DataTable` with `StackWide`.
- Columns: Invitee (the row header, the stored spelling with `<wbr>` after the @, no `.col-wrap`: it breaks only there),
  Role and scope (`.person-cell`: the role's label over its scope, "Any speciality" for a Coordinator or Committee member
  kept to none, Q18; the institution or College too for the Administrator), Issued (`.inv-when`: the South African date
  over its time, "09:22 SAST"; a resend's is the new link's, and nothing says "Resent", F2), Last day (the last South
  African calendar day the link works, F7), Delivery, and the row's actions (`.col-actions`). Only the dates hold to one
  line; Delivery is `.col-wrap` with a 7.5rem floor, so "delivered" and "address" stay whole between 901 and 1100px.
- Delivery is a state word with an icon, no badge (Q15): Being sent (`clock`, muted), Sent (`circle-check`, success), Not
  delivered and Check the address (`circle-alert`, warning, 600) (`.delivery`, `--sending`, `--sent`, `--warn`). Its
  explanation is a note row under its row (`tr.has-note`, then a second `<tr>` with `td.history-note.history-note--warning`
  across every column): from the second failed email of one invitation (`Invitation.FailuresBeforeAddressCheck`) that the
  mail server may be refusing the address, to check it, and to revoke and issue again if it is wrong
  (`InvitationText.CheckAddress`); then "Resend emails a new link in place of the current one, which then stops working."
  (`InvitationText.ResendRetiresTheLink`). The row's Resend names the note's paragraph with `aria-describedby`.
- Rows not delivered come first, newest first among them, then the rest newest first (`ListActiveInvitations`, after
  `Invitation.DeliveryOf`). A row not delivered offers Resend (`refresh-cw`) before Revoke…; any other row Revoke… alone;
  both `.btn .btn-sm .btn-outline`, named by the row ("Resend the Trainee invitation to …", distinct by
  `RowNames.Distinct` with the SAST time).
- Revoke… confirms (T264): `ConfirmDialog` "Revoke this invitation?", its body the invitation and its scope, what stops
  working, that an address is never corrected in place, "Revoking cannot be undone.", "Keep the invitation" and the red
  "Revoke invitation". Its result, in the page's `ActionResult`, focused: "**Invitation revoked.** The link sent to … no
  longer works: nobody can register from it." with "Invite another address as Trainee, Paediatrics / Paediatrics" to
  `OnboardingLinks.InviteFrom(id)`, which Invite a person fills from it.
- Resend's result is the OneTimeLink (below), with "It works until ‹last day›. It is shown here until your next action,
  then never again." A refusal is the command's own words (`InvitationIssueRefusedException`), anything else fixed words,
  logged; the list is read again after every resend, and a refusal takes the focus once its row no longer offers Resend.
- Expired, not used (Q9): past their last day unused, for 30 days on the South African calendar, newest first; each leaves
  once a new invitation goes to its address or an account holds it (compared normalised, S4). "Invite again" (`user-plus`)
  to `OnboardingLinks.InviteFrom(id)`, named "Invite again ‹address› as ‹role and scope›" (the visible label first).
- Loading: `p.loading-line[role=status]` "Loading the invitations." and a skeleton card of `.skel-*` bars. A failed read:
  `StatePanel`'s danger Alert with Try again, "Could not load the invitations. Nothing has changed. Try again, or come back
  in a few minutes.", never the exception's text (T329).

**The OneTimeLink** (T373, S10; `Admin/Invitations/OneTimeLink.razor`): what an issue or a resend made, inside the page's
`ActionResult`, which takes the focus. A success `Alert` (its first sentence bold), `label for="otl-link"` "Registration
link for ‹address›", `input#otl-link.form-control` read-only holding the real link (`InvitationLinks.RegistrationUrl`,
selectable, in the mono face), Copy link (`copy`; `wombat.copyText`, no inline script), `p#otl-said` `aria-live="polite"`
("Link copied." and the button "Copied", or "Could not copy. Select the link and copy it yourself."), and `p.otl-help`.
Below 641px the field stacks over its button, both full width and 44px. **The link is cleared at the start of every action,
refusal or navigation** on the page that holds it, and never restored (M5): nothing stores it.
- Resend is never disabled by its own resend (T234): it carries `aria-disabled` while it runs, and a second press sends
  nothing. Every other row's Resend, and every row's Revoke…, is disabled while it runs (the issue form is a page of
  its own since T373, Q1): the native `disabled` of T234's race rule above (§ Button system), which is not the
  `aria-disabled` and `.is-unavailable` of an action the design says is unavailable, since the rows are available again
  the moment the resend answers (T373 fix pass, R3). Every refusal on the page is shown through `RefusalText`.

**The MSF campaign list's row links** (T225, `/msf/campaigns`) are named by what their page lets the coordinator do in
the row's state, in the campaign page's words (`MsfCampaignText.CampaignLinkLabel`, `ReportLinkLabel`), never "Edit" in
every state:

| Campaign state | Campaign page link | Report link |
|---|---|---|
| Draft | Manage | none |
| Open | Manage | View report |
| Closed, Under review | View campaign | Review and release |
| Released | View campaign | View report |
| Withdrawn | View campaign | none |

A draft has no responses to report and a withdrawn campaign is never released, so neither row links to a report, as
the campaign page offers none there. Each link's `aria-label` starts with its visible label and names the row
("Manage: the campaign for Sipho Dlamini (Annual MSF, closing 2029-03-21)", `MsfCampaignText.RowLinkName`), as the row's
Withdraw… button does ("Withdraw: the campaign for …", T206); where two rows would read the same, `RowNames.Distinct`
adds the state (T280).

**The MSF campaign list** (T369, flow 10, L1–L9): its header's actions are New campaign (primary, plus icon) then MSF
coverage, stacked full width at 390 (`.msf-header`). Its `h2` is "Campaigns (2)", a plain count, over a
hand-written table with both stack classes, stacked at 900px and below (T323; build review D2: as a `DataTable` `Stack`
its seven columns split names from 641 to 900px), captioned "MSF campaigns, newest first. Counted by respondent group: this list never shows who was
invited or who responded.", newest first by creation (M1): Trainee (the row header, `.trainee-cell`, a name alone),
Template over its kind (`.kind-line`), State (a badge), Invitations, Responses ("—" until the campaign has opened,
`HasOpened`, T270), Closes (`.nowrap`), and the row's actions in `div.actions-cell`, a column of 44px buttons at 390
(A.7.5). Withdraw… confirms in the page's `ConfirmDialog` ("Keep the campaign" / "Withdraw campaign"); its result (its first sentence bold, as on the campaign page; L4,
build review D11), or "Not withdrawn. …", takes the focus at the top. Loading is the section's heading over skeleton rows ("Loading MSF
campaigns."); a failed read is "Could not load MSF campaigns. …" with Try again (T329).

**The MSF report page** (`/msf/reports/{id}`; T369, flow 10, round 3's R boards). One column at the report's measure
(`.msf-page .msf-page--measure`), in this order: the status card, the groups, the release section, then what was released.
Its words are `MsfReportText`'s; every date ISO and every moment "2026-10-14 16:34 SAST" (T325).

- **Header.** "MSF report for Lerato Molefe" (h1, tab and crumb), the subtitle "Default MSF · Multi-source feedback ·
  2026-10-14 to 2026-10-28", and "Open its campaign page" alone on its line under it (`.review-progress-link`, 24px, 44px
  at 390; F9). Loading and failed it reads "MSF report"; an unknown or out-of-scope id is "Report unavailable", "The
  selected report could not be loaded." and an outline "Go to MSF campaigns". A failed read is the fixed sentence "Could
  not load this report. Nothing has changed. Try again, or come back in a few minutes." with Try again, never the
  exception's text (T329).
- **The status card** (`.status-card` on `.detail-card` with the activity page's stripe, by class only: `--emphasis` on
  Draft and Under review, `activity-status--others` while Open, `--done` Released, `--declined` Withdrawn; F7, M8). Its
  badge (`BadgeFor.MsfCampaign`) and its line as the card's h2 ("Still taking responses, until 2026-10-28.", "Ready to
  release: every threshold is met.", "Not ready to release.", "The report has been released to the trainee."). Then:
  - while Draft or Open, "The responses are read once the campaign has closed and every address has been removed." and
    **no group's results** (F1). The handler sends none before the campaign has closed, for every reader
    (`MsfAggregationService`), so the page cannot show them; the counts still say how far it is;
  - once closed by the hourly job (`ClosedByUserId` null), "Closed by itself on 2026-10-29, once 2026-10-28 had passed."
    (F5);
  - the threshold checklist (`.threshold-list`): "3 responses, of the 5 needed.", "0 respondent groups reporting, of the 2
    needed.", each `.is-met` or `.is-short` with its mark, then the rule line (`.is-rule`), "A respondent group reports
    once 3 of it have responded; a group with fewer is suppressed." Released, R7's one-liner (`.report-line`) in its place:
    "2026-10-14 16:34 SAST · 8 responses, with 5 needed · 2 respondent groups reporting, with 2 needed", the separators
    `aria-hidden`;
  - learner feedback's "Teaching contexts that responded: 2 (Student tutorial, Ward round)", named only here (T164);
  - "Evidence for" (h3), each EPA "PAED-010 — …"; before release, an EPA the release would drop
    (`MsfCoveredEpaDto.WillBeRecorded`, the release's own predicate; M6) is named, "PAED-012 is no longer on Lerato Molefe's
    curriculum and will not be recorded." (the trainee named, never a pronoun, in every MSF sentence: T369, D3); released, "…: not recorded" after an EPA whose record was not written, and "Recorded on the
    portfolio: …". A campaign naming no EPA says so;
  - while Open, the actions over a rule: **Close campaign…** (outline) and "Release is offered once the campaign has
    closed. It closes by itself once 2026-10-28 has passed; close it sooner here.";
  - once the trainee's programme has ended, a standing warning under the line (`MsfCampaignText.ProgrammeEnded`).
- **By respondent group** (h2, once closed): "As Lerato Molefe will read it once released." ("reads it" once released,
  "would have read it" once their programme has ended, M5) and the rating scale's note; the groups' cards
  (`MsfGroupCards`, in the enum's order, Consultant above Nurse, M2): "Consultant · 4.33 average rating, from 3 responses",
  the question once, the comments verbatim; then the suppressed line, named and never counted: "Suppressed: Peer doctor,
  Allied health professional. Fewer than 3 responses each, so their ratings and comments are not shown here. Lerato
  Molefe sees nothing of them, not even that they answered." (the last sentence dropped once released).
- **The release section**, last, while under review (`.release-section`, `--emphasis`): "Release to Lerato Molefe" (h2);
  the check line (`.submit-check`) "When you release:" with who reads it, the evidence records it writes ("2 evidence
  records are written to Lerato Molefe's portfolio, for PAED-010 and PAED-012."; the line drops for a campaign naming no
  EPA), the mail ("Lerato Molefe is sent an email saying a report has been released, with a link to MSF reports.", or
  "No email is sent: Lerato Molefe can no longer open MSF reports." once the programme has ended, F4), and "It cannot be undone.";
  the narrative with its counter (§ Form system); the level (`.msf-narrow-field`), only for an MSF; then over a rule
  (`.release-actions`) **Release to trainee…** (outline; the dialog's button is the primary) with "If it should never be
  released, withdraw it on its campaign page." its last words a 24px inline link (`.msf-inline-link`, S15). A release not
  ready is `aria-disabled` with `.is-unavailable`, its reason beside it in `.move-reasons` and named by
  `aria-describedby`: "Release to trainee: Release needs 5 responses; 1 has come back. If it should never be released,
  withdraw it on its campaign page." The groups' reason ends with the same link (round 3 check item 2).
- **As released** (h2, released): the narrative and the level as they were given (`dl.stored`), in no field (T246 review).
- **Close and Release confirm** through `ConfirmDialog`, rendered inside the page's column so the phone rules reach them
  (M10). Close is danger, since it destroys (the unused links stop and every address goes): "Close this campaign now?",
  "Close the campaign for Lerato Molefe (Default MSF, closing 2026-10-28) before its last day?", the unused links (the
  invited less the responses, a count and never whose), the addresses removed, the responses kept, "Closing cannot be
  undone.", Keep it open / Close campaign. Release is primary (F8): "Release this report to Lerato Molefe?", who reads
  what (the groups shown by name), the records it writes and any it drops, the level, the mail line (or F4's), "Releasing
  cannot be undone: …", Not yet / Release to Lerato Molefe.
- **Results.** Close's result, "Campaign closed and anonymised for review. Every respondent's email address has been
  removed.", and Release's, "Report released to Lerato Molefe.", head the page in an `ActionResult` and take the focus
  once the dialog has closed. Either action reads the report again, done or refused (T225), keeping the narrative and
  level typed. A refusal sits beside the button that sent it while that button is still there, a danger `Alert` with the
  focus back on the button: "Not closed. …" in the status card's actions (R16), "Not released. … It is still Under
  review." above Release (R17). Once the report read again no longer offers that button (closed, released or withdrawn
  elsewhere, T246), the refusal heads the page instead and takes the focus. A handler's own refusal shows in its words
  (`RefusalText.WordsOf`); anything else is a fixed sentence and goes to the log. Neither action can be sent twice at once.
- **The release mail** (round 1 Q8): sent after the release's save through `AccountNotices`, only while the trainee is
  current (F4), naming the questionnaire, the day and the releaser, with a link to MSF reports and none of the feedback
  (`MsfReportReleasedEmail`). A failed send never fails the release.

The campaign's own subject never reads the report on this page (T269). A trainee who also coordinates, or an
Administrator who is the subject, is admitted to it by role, and the handler admits the subject to the released report.
So the page sends them to their own copy, `/msf/my-reports/{id}`, replacing its address in the history so that Back does
not return to it, and renders nothing of the report meanwhile, only the `StatePanel`'s skeleton. That is the navigation
inside a circuit. A page load (the address bar, a bookmark, a link from outside the app) is the page's prerender, where
the same `NavigateTo` is the server's redirect, a 302 to `/msf/my-reports/{id}` with nothing of the report in it, because
`Wombat.Web.csproj` sets `BlazorDisableThrowNavigationException`. No page links the subject here (the campaign list and
the campaign page leave out a campaign about the caller), so the page load is the usual way in; `MsfReportPageFlowTests`
covers it and `SubjectReadsOwnReportTests` the circuit. Whether a copy is the caller's is the handler's answer
(`MsfCampaignAggregateReportDto.IsSubjectsCopy`), the same answer that leaves the teaching contexts unnamed (T164). The
trainee's page shows only a copy marked that way, so neither page names a context to the subject. The flag says which
page shows a copy, never what a copy may name: the portfolio PDF's copy is not marked, and the trainee reads it. The
trainee's page admits Coordinator as well as Trainee and Administrator, so that every role this page admits can open the
page it is sent to. The nav still offers MSF reports to Trainee alone.

The state's words are `MsfCampaignText.State` ("Under review", never the enum's "UnderReview"), which the campaign list
and the report print too. Its badge is `BadgeFor.MsfCampaign`:

| Campaign state | Badge |
|---|---|
| Draft | `badge-draft` |
| Open | `badge-submitted` |
| Closed, Under review | `badge-accepted` |
| Released | `badge-completed` |
| Withdrawn | `badge-declined` |

**Their MSF reports** (`/msf/my-reports`, `MyMsfReports.razor`; rewritten 2026-10-15, T369, flow 10, boards R3-M1 to
M11). The list only: "Your released reports", a hand-written table with both stack classes (stacked at 900px and below),
captioned "Your released MSF reports, newest first", `scope="col"` on its headers: Report (the row's header, the
template over its kind, `.kind-line`), Released ("2026-10-14 16:34 SAST", `.nowrap`) and View, an outline small link
named for its row ("View the Default MSF report, released 2026-10-14"; `RowNames.Distinct` where two would match). No
Responses column (F3): `ListMsfCampaignsForTraineeQuery` returns `MsfReleasedReportDto`, which carries no count, since
the campaign's total took in the suppressed groups. None: "No released reports". Loading: the section's heading, a status
line and skeletons; a failed read fixed words with Try again (T329).

**Their report** (`/msf/my-reports/{id}`, `MyMsfReport.razor`, S6) is a page of its own under MSF reports (the owner
table): its h1, tab and crumb "{template}, released {yyyy-MM-dd}", its subtitle "{kind} · Released {SAST}". One column
at the reading measure (`.my-report`, 52rem): Narrative (`.narrative`, its line breaks kept), What your colleagues said
(the intro "Grouped by respondent role; no one is named." with the rating scale's note, then `MsfGroupCards` with
`ForTrainee`: each shown group and its average, no count, T249; for learner feedback "Teaching contexts that responded:
n", never their names, T164), On your portfolio ("Recorded as evidence on {SAST}:" and each recorded EPA a link to its
page under My progress, `ul.portfolio-links`; an EPA not recorded is left out; none recorded, or none named, reads "This
report records no evidence on your portfolio."). It shows a report only when the handler marks the copy theirs
(`IsSubjectsCopy`) and it is Released. Any other id, not theirs, not released or unknown, sends them to their list,
replacing the address in the history, where one info alert above the list says "That report could not be found. Your
released reports are listed below." and takes the focus as the page loads (`/msf/my-reports?unavailable=true`, M11); a
failed read is the load error with Try again, never that alert (M10). While loading or failed the header reads "MSF
report".

**The trainee's copies of a released report** (`/msf/my-reports` and the portfolio PDF's feedback section,
`MsfSectionComponent`) print nothing of a respondent group below the category threshold: not its label, its answers or
its own count (T249). The PDF used to print "Nurse: 1 responses" above "Below minimum threshold", an exact count under a
group's name, which is what the threshold hides. When the PDF leaves any group out, it prints one line, however many
were left out: "Respondent groups with fewer than N responses are not shown, to protect the respondents' anonymity." N
is the campaign's category threshold. The line explains why the printed groups add up to less than the total, and it
names none of them. A count of one is singular: "1 response", "(1 rating)", and every number prints the same on any
host (invariant culture, so an export is the same bytes, T078).

The two copies differ in one respect. The web copy prints no count at all: no total since T369's F3 dropped their list's
Responses column, and no group's count. The PDF prints
the total and each printed group's count ("Consultant: 3 responses"), and a required rating's "(3 ratings)" is the same
figure. So the total less the printed counts is the hidden groups' count together, and with one hidden group it is that
group's own; if the template allows only one other group, it also says which. That says at most who took part, never
what anyone answered, and it is accepted, as the campaign page accepts it for the coordinator (T217 review above) (T249
review). The PDF prints a question's prompt as a label, ": " after it only when the prompt does not already end a sentence
(`MsfSectionComponent.Labelled`, T369, T270: never "performance.: Avg 4.0"). Dropping the group and rating counts from the
PDF would match the web copy exactly; that is the operator's
call, not made here, since T249 asked for the counts to be kept and pluralised. The coordinator's report page is not
changed: it still shows a suppressed group's card, without its answers.

**Committee agenda** (T131 slice 4; rewritten 2026-10-12, T361, flow 07, round 3's R2-Spec). The agenda is the review
page's spine: one line per EPA due in the window, then the chair's lines. One line opens at a time to stage a decision;
a staged decision is shown in its line. There is no deferral (D53): every line left unstaged when the review is ratified
reads "Not decided at this sitting", with the decision's optional sentence. The caption counts what is staged. The page
is drawn by `Pages/CommitteeDecisions/Review/AgendaTable.razor`, every sentence by `ReviewWords`, and a formative review
has no agenda. The section (`#agenda`, h2 "Agenda") holds:

- The caption, "15 EPAs for 2026 S2 · 3 staged" while the review is in progress ("· none staged" before the first), the
  count alone otherwise; "Review started." atop the table, in the page's one result region, once Start has answered.
- Under it, what the lines mean now: on a decided review "Fixed when the committee's decision was recorded: ratifying
  issues exactly these." (with "Only a decision that no longer fits the trainee's curriculum can still be removed." where
  one does); once ratified "Nothing is pending: ratifying the review issued what was staged as STARs, and the agenda
  names each one." or, where nothing was staged, "Nothing was staged when the review was ratified, so ratifying it issued
  no STAR."; on a withdrawn review that nothing is pending and why (`#agenda-intro`).
- The EPAs a STAR already decided in their window, in the scheduling preview's words: "Already decided in this window,
  so not on the agenda: PAED-001 and PAED-012." (`#agenda-decided-in-window`, T215).
- A `.clinic-table.agenda-table` of five columns: EPA (the row header: the code in `.agenda-epa-code` over the title in
  `.agenda-epa-title`, which wraps), Window ("2026 S2" for a semester, "2026" for an annual EPA), State (the badge, and
  under it each sentence in a `.agenda-line-detail`), Evidence ("3 items") and Action. The Action column is the chair's
  alone (T213): anyone else reads four columns, never an empty fifth. A line the chair can do nothing on beside one that
  offers something says why in its cell (T211).
- **Stage.** A line still due and unstaged at a review in progress offers Stage (`.btn .btn-sm .btn-outline`, named
  "Stage a decision on PAED-001", `aria-expanded`). It opens the line in place: the line's row and the row under it
  (`tr.is-editing.agenda-form-row`, one cell spanning the table) take `tr.is-editing`'s stripe, the form is
  `AgendaLineForm` (below), and the focus moves to Authorised level. One line is open at a time (E9): opening another
  keeps the first's typed form as a draft, and "Draft kept" (`.agenda-draft-kept`, muted) stands beside its Stage, whose
  name then ends "(draft kept)"; that Stage reopens the line as typed. A draft lasts until it is staged, cancelled or the
  page is left: the page holds it, in no storage.
- **A staged line** says its decision in round 3 item 30's words: "Level 5 · issued 2026-10-05 · no expiry." (or "·
  expires 2026-10-25."), then "Rests on 2 items of the snapshot: Mini-CEX (Paediatrics) #12; Case-Based Discussion
  (Paediatrics) #13.", then the hints the staging form gave ("Only one item is named. …", "None of the named items is about
  PAED-002."). A line at a sitting before the trainee's six full months of training (T430) says first, whatever its state,
  "Added by hand before six months of training, which end on 2026-07-14: the College assesses a trainee only after them.":
  the planner puts no line there, so the coordinator or the chair did. A chair's line starts "Added by the chair.", and where a STAR from another sitting already decides its window
  its decision reads "STAR #2 decided it at 4 in this window; this decision, level 5 · issued 2026-12-01 · no expiry,
  decides it again." (T363). A decided line reads "STAR #1. Level 5." or "STAR #2. Level 4, expires 2026-10-25." (T363).
  An EPA no longer in force carries "(no longer in use)" after
  its code (T273). Its action is Remove… (`.btn .btn-sm .btn-outline`, named "Remove the staged decision on PAED-012"),
  which opens a `ConfirmDialog`: "Remove the staged decision on PAED-012?", "Its level 5, its rationale and the 2
  snapshot items it rests on are discarded. PAED-012 is due at this sitting again.", the safe button "Keep it" and the
  danger fill "Remove the decision". On a decided review the one Remove left is on a decision that no longer fits the
  trainee's curriculum (T165).
- **Results** sit in a row under their line (`tr.agenda-result-row`): "Pending entrustment decision staged.", "Pending
  entrustment decision removed.". Each takes the focus.
- **Not decided at this sitting** (E1): once the decision is recorded, every line left unstaged, closing or optional
  alike, reads that badge with the decision's `UndecidedNote` under it, the same words between Record and Ratify; the
  line DTO's `ReadsNotDecided` says which. A withdrawn review's lines read "The review was withdrawn before deciding it."
- A line whose window another sitting has decided reads "Decided elsewhere" (T235), with the sentences below; it is
  optional, never counted as not decided, and offers Stage while the review is in progress ("A decision staged on it
  decides it again.").
- **The foot form**, "Stage a decision on an EPA not on this agenda" (`#agenda-foot`): the same `AgendaLineForm` with an
  EPA select over the trainee's curriculum (StarCurriculum, T167). Staging it adds the chair's line ("Added by the
  chair."), and the result sits under that line. An EPA no longer decided in its window (T235) is named in the notes
  card with a "Stage PAED-003" button that chooses it in the foot form.
- No list of EPAs another panel decides, and no sitting-order warning: one committee decides every EPA, the neonatal EPAs
  4 and 5 included (T431, the College's answer to Q13), so a panel's agenda holds every EPA due for the trainee.
- **Stacking** (round 3 item 20): the table's container (`.agenda-table-container`) is a query container; below 760px
  of its own width each line stacks into a block of its cells, the header row visually hidden. The markup carries its
  table roles explicitly (`role="table|rowgroup|row|rowheader|columnheader|cell"`), so a stacked line keeps them, and the
  stacked open line's stripe is the row's own edge (`.agenda-line.is-editing`, the one new rule).

**The line's form** (`AgendaLineForm`, `.agenda-form`). Its h3 "Stage a decision on PAED-001"; the refusal at its top
(the page's result region, taking the focus); the standing in one line (`.agenda-form-standing`): "Year 4 target 5 · no
STAR yet · 3 ratings in the review window · MSF: None released yet", each part read apart, and a part that failed reads
"Standing could not be loaded." once in its place (round 3 item 11). "Rating chart for PAED-001" (`.chart-jump`, a link
alone on its line, 24px; 44px below 641px) moves the focus to the chart's heading, where "Back to PAED-001's line"
(`.chart-back`, drawn in the chart's head while the line is open) returns it (C2). "Evidence it rests on" is one field,
a form group (`fieldset.form-group.snapshot-pick`): this EPA's lines first, by instrument A–Z, each a tick (the whole
label its target: "Mini-CEX (Paediatrics) #12 · Thandi Zulu Rated 5 · 2026-09-23 · Completed") and Read; the other lines
behind "Show the other 6 snapshot lines" (a button with `aria-expanded`), grouped by EPA (`.snapshot-pick-group`). Only
lines a decision may rest on are offered (never a supervisor report, D38). The hints are said under the ticks, never
enforced, and are not a live region. Then Authorised level (the rungs of the EPA's ladder, its help naming the ladder),
Issued on (today on the South African calendar), Expires on (optional), Rationale. **Stage pending decision** is
`aria-disabled="true"` with `.is-unavailable` until a line is ticked, never natively disabled, with "Name at least one item
of the evidence snapshot." beside it, named by `aria-describedby`; pressed then, it moves the focus to the reason (round 3
item 16). What the form can tell is refused at its top before anything is sent, each field marked with its own message
and `aria-invalid` (T324): "Not staged. An expiry date must be after the issue date.", the server's refusals likewise.
Cancel discards the draft, closes the line, and returns the focus to its Stage.

**Read, in place** (`EvidenceReader`, `.evidence-reader`; C3, round 3 item 8). Read on a line swaps the form for the
activity as it is now: flow 03's `ActivityStatus` (with no action), `ActivityAbout` and the form read-only
(`ActivityDetail`), no action and no move, even to its assessor. Its h3 ("Mini-CEX (Paediatrics) #12 · PAED-001", the
staging form's level) takes the focus; the activity's About and form sections sit under it at h4 (review D1). Where the state moved since Start, "Now Completed. Frozen at Start as Awaiting review." stands under it: the
snapshot keeps the state at Start, and the hints read that. "Back to PAED-001" restores the form as typed and returns the
focus to the Read that was pressed.

The badges. Each says the state in words, and the three kinds of "still due" share one badge and differ by label:

| State | Badge |
|---|---|
| Due at this sitting, Due by year end, Partial period, As opportunity allows | `badge-draft` |
| Staged | `badge-submitted` |
| Decided, Decided elsewhere | `badge-completed` |
| Not decided at this sitting | `badge-accepted` |

Every Not decided badge is amber (`badge-accepted`), on this page, the trainee's reviews and the decisions-due page
alike (T361, D53): a line not decided at a sitting wants attention again, it is not a refusal. Another panel's decision
uses the same badges: Not yet decided is `badge-draft`, On the agenda of an open review is `badge-submitted`, Decided is
`badge-completed`, Not decided is `badge-accepted`, and Missed is `badge-declined`. "Missed" is computed when the page is
read, never stored: the window has ended with nothing decided, not decided at a sitting that counts (E3), or on an open
review's agenda. An EPA decided as opportunity allows, in a partial period, or in a window that ends before the trainee's
six full months of training (T432), is never missed.

The review is read again after every action on the page, done or refused (T260), and on Refresh: the review with its
agenda through `GetCommitteeReviewByIdQuery`, then the staged decisions, the sampling report, the MSF count and the
standing, each apart. A read that fails is a warning in its own section, never red beside the action's success, and what
was last read stays in view.

**The sitting bar** (`SittingBar.razor`; 2026-10-12, T361, flow 07; E2, E7, E8; round 3 items 14, 21, 28). A section
named "The sitting" by a visually hidden h2, directly under `PageHeader`: the state badge (`.sitting-bar-state`), the
count (`.sitting-bar-count`: "15 EPAs on the agenda" before Start, "3 staged" in progress, "Satisfactory Progress · 3
decisions to issue" once decided, "Satisfactory Progress · 3 STARs issued" or "· no STAR issued" once ratified,
"Formative check-in · no decision recorded" for a closed formative review), before Start the mode and evidence window
(`.sitting-bar-mode`: "Summative · evidence 2026-01-01 to 2026-12-31", "Formative: an interim check-in, no binding
decision"), on the chair's bar while the review is in progress Present from the decision form's ticks
(`.sitting-bar-present`: "Present: the chair · one more member needed", "4 present · quorum met"; not live), and the
next act (`.sitting-bar-actions`): Start review…, Go to the decision (moves the focus to the Decision heading), Ratify… or
Close review….

- **The chair's bar** (`.sitting-bar`) is drawn when an act is the chair's. Its stripe is the action blue
  (`--secondary-color`), and from 641px it sticks under the 56px top bar (`position: sticky; top: 56px; z-index: 1`),
  one line, Present dropping below 1024px (E8). `js/sticky-offset.js` measures it into `--sitting-bar-h`.
- **A reader's bar** (`.sitting-bar.sitting-bar--reader`) is static under the title and scrolls away. Its stripe is
  `--input-border`, or the action blue where the reader may start the review (`.sitting-bar--starts`, E2). It holds the
  who-may-act sentence (`.sitting-bar-sentence`, `#sitting-sentence`), and while the review can still change (scheduled,
  in progress, decided) "As of 14:02 SAST" (`.sitting-bar-as-of`, `role="status"`; "As of 2026-10-04 14:02 SAST" when
  read on another day, E7) and Refresh. Refresh reads the review again in place, keeps the scroll and the focus (it is
  never disabled by its own read), and says what changed: "As of 14:31 SAST. Now Decided.", "… Now 4 staged." or "… No
  change." (21). The page also follows the review live (T362): a change committed anywhere (a stage, a removal, Start,
  Record, Ratify, an appeal) reads it again in place the same way, moving the time and saying "Now Decided." or "Now 4
  staged." only when that changed, never "No change."; Refresh stays.
- Below 641px every bar is static and stacked, its buttons full width at 44px.

**The chair's controls** (T213; rewritten 2026-10-12, T361). The page offers each control to exactly the people its
handler lets use it, in exactly the states its handler takes it, by what `GetCommitteeReviewByIdQuery` says the caller
may do: `CallerChairs`, `CallerResolvesAppeals` and `CallerMayStart`, computed by the predicates the handlers demand
(`CommitteeDecisionAuthorization.Chairs`, `ResolvesAppeals` and `WorksOnReview`), and `TraineeElsewhere`, the trainee
check every chair's action and Start also demand (`CommitteeTraineeScope`). The chair's acts live in the chair's sitting
bar and in the agenda's lines; readers see the who-may-act sentence, controls not drawn. Record is held back only by the
quorum (and, on an entrustment-only review, by nothing staged, E4).

- **Start** is offered on a scheduled review to the chair, a member of the panel who may sit on it now
  (`PanelSeat.SittingAt`, T279), a coordinator of the panel's institution and an Administrator (T194, E2), never while
  the chair cannot act (Q11: the handler refuses it too, with `ChairCannotAct`'s sentence, to which a scheduled review's
  bar adds "Once one is, the chair, the coordinators of the panel's institution, those of its members who are active
  committee members there, and an Administrator can start this review.", T363) and never while the trainee
  trains elsewhere. Anyone else reads "Only the coordinators of the panel's institution, and those of its members who
  are active committee members there, can start this review." in its place. Start review… opens a `ConfirmDialog`:
  "Start Lerato Molefe's review for 2026 S2?", "Starting freezes the evidence: the 9 items observed from 2026-01-01 to
  2026-12-31 (8 activities and the MSF campaign report) become this review's snapshot, each in the state it is in now.
  Anything finished later is not added." (counted by `GetStartPreviewQuery`, the code Start runs), T173's "Starting now
  leaves out 1 feedback campaign that closed in this window and is not yet released." when it applies, "Not yet" and
  "Start review". "Review started." sits atop the agenda.
- **The chair alone** is offered the decision form and Record decision… (while the review is in progress), Ratify…
  (once decided), Close review… (a formative review in progress), the staging forms, Stage and Remove…, and only while
  the chair may sit at the review now (`PanelSeat.SittingAt`, T256). A chair who has since lost the CommitteeMember role,
  moved institution, been deactivated or been given Trainee is offered none of them; the bar says why, to every reader,
  in `ChairCannotAct`'s words ("The panel's chair, Thandi Zulu, cannot take the chair's actions now: … A panel
  administrator must seat a chair who can."). When the trainee trains elsewhere the bar says
  `TraineeElsewhere`'s sentence instead, and nothing is offered (a global Administrator excepted, whom the check does
  not refuse).
- **What a reader reads** in the bar while a chair's action is open: "Only the panel's chair, Thandi Zulu, can stage
  entrustment decisions and record the committee's decision." (`CommitteeDecisionWording.OnlyTheChairSits`), "… can
  ratify the committee's decision." (with removing a staged decision that no longer fits, where one does), "… can close
  this review.". Under appeal the Appeals section names who resolves it (`#appeal-body-note`, `.appeals-who`), only those
  who can act now (`AppealBody`, T237): a reader who holds a seat and cannot act now (a Coordinator in the External seat,
  T366 F7) reads this line and is not named in it; the appeal body alone is offered the resolve form, and only under
  appeal.
- **The Appeals section** (T366, flow 09, board R3-3): each appeal as `AppealEntry` in `ul.appeal-list` ("Appeal by Nomsa
  Mahlangu", its badge, "Heard by …" while open), then the resolve form or the who-may line. The resolve form
  (`.resolve-form`) carries the quorum line beside Resolve appeal (`p.quorum-line#appeal-quorum-line`, `aria-live`
  polite, filled while Remitted is chosen; the panel's shortfall in its place, Resolve appeal then `aria-disabled` with
  `#remit-reason`), and its refusal after its actions, led "Resolve appeal was refused:" so it does not repeat the line
  (M8). A remit short of a category, a rationale or a quorum is refused there with nothing sent; otherwise Remit opens
  "Remit Nomsa Mahlangu's appeal?" ("Satisfactory with Observations replaces Inadequate Progress — Additional Training.",
  who sat, "This closes the 2026 S2 review. Nothing reopens it, and no STAR changes.", Go back, Remit the appeal) and
  Dismiss "Dismiss Nomsa Mahlangu's appeal?" ("… stays in force.", "This closes the 2026 S2 review. Nothing reopens
  it.", Go back, Dismiss the appeal), each a `ConfirmDialog` as built: Go back takes the first focus, and closing returns
  it to Resolve appeal with what was typed kept (F6). "Appeal resolved." heads the section; a refusal from the server
  sits after the actions, or heads the section when the review read again no longer offers the form.
- **Ratify…** opens a `ConfirmDialog`: "Ratify and issue 3 STARs to Lerato Molefe?", each STAR it issues ("PAED-010 at
  4, issued 2026-10-05, expires 2026-10-25"), "PAED-002 and 11 others were not decided at this sitting.", "Ratifying cannot
  be undone: nothing on this review can change afterwards.", "Not yet" and "Ratify and issue 3 STARs"; nothing about
  mail. Short of a quorum (`QuorumShortfall`) Ratify… is `aria-disabled` with `.is-unavailable` and its reason beside it
  (`#ratify-reason`), never natively disabled; pressed, it moves the focus to the reason. "Decision ratified." sits under
  the bar.
- **Close review…** opens "Close Sipho Ndlovu's formative check-in?", "It records no decision and issues no STAR.
  Nothing on it can change once it is closed.", "Not yet" and "Close review". "Formative review closed." sits under the
  bar.
- Every dialog's safe button is "Not yet", Remove's "Keep it", and it has the focus when the dialog opens (round 3 item
  22). Every result and refusal sits beside its control in the page's one `ActionResult` and takes the focus once drawn
  (round 3 item 15); `scroll-margin-top` and `html`'s `scroll-padding-top` keep it clear of the top bar and the chair's
  stuck bar.

**The decision** (`DecisionForm.razor`, `#decision`, h2 "Decision"; round 3 items 7, 16, 21; E1, E4; T324). Below the
agenda until the decision is recorded, then above it. For the chair while the review is in progress: Category (a
progression review only; opens on "Select a category…"), Rationale, "About the EPAs not decided (optional)" with the help
"The registrar sees this once the review is ratified." (the decision's `UndecidedNote`, D53), Conditions, and Present
(every member who may sit, the chair ticked and locked; T165). Under it, beside Record decision…, the quorum line
(`.quorum-line`, `#quorum-line`, `aria-live="polite"`, the page's one live region besides the results): "Only the chair
is ticked. A committee decision needs at least two panel members present: the chair and at least one other.", "4
present: the chair and 3 others. The quorum is met."; a panel that cannot sit a quorum shows that reason
(`PanelShortfall`) instead, and ticking cannot cure it (7). Record decision… is `aria-disabled="true"` with
`.is-unavailable` while the quorum falls short, named by the quorum line, or while an entrustment-only review has nothing
staged, with "This review decides entrustment only, so stage at least one decision before recording it." beside it
(`#record-reason`, E4); never natively disabled, and a press then moves the focus to the reason (16). Available, the
hint beside it says what Recording does ("Recording fixes the 3 staged decisions, and records the 12 EPAs not staged as
not decided.", `#record-hint`, not live). A missing category or rationale is refused at the form's top before any dialog,
taking the focus, each field marked with its own message ("Choose a progression category.", "Give the committee's
rationale."; never the model's property name, T324), everything typed and ticked kept. Then a `ConfirmDialog`: "Record
Satisfactory Progress for Lerato Molefe?", "Fixes 3 staged decisions: PAED-001 at 5, PAED-010 at 4 (expires 2026-10-25),
PAED-012 at 5.", "Records 12 EPAs as not decided: PAED-002, … and PAED-015." (every unstaged line, due and optional
alike, E1), "Present: …", "Afterwards only a decision that no longer fits the trainee's curriculum can be removed.",
"Not yet" and "Record decision". "Decision recorded." sits in the Decision section, now above the agenda, which shows the
outcome, the rationale, "About the EPAs not decided: …", "Conditions: …" and "Present: …"; a ratified pre-graduation
review's current decision then sums up what ratifying issued (`#decision-graduation`, T363): "STAR #6 to #17 on PAED-002
to 009, 011, 013, 014 and 015; STAR #18 on PAED-010, which supersedes STAR #2.". Anyone else reads the
recorded decision, or "No decision has been recorded yet.". "Outcome Deferred" is a progression category, recorded and
ratified like any other; it is not a deferral.

**A refusal never says whether an id exists** (T194). Every committee command and every read of a review authorises
before it looks at anything else, and gives an id that names nothing the same sentence as one out of the caller's reach,
before any state check. Each gate has one sentence, which the page prints as it is (`RefusalText.WordsOf`): "The committee
review could not be found among the reviews you can view." (the review page and its sibling reads, a trainee's own review
before ratification included, and since T279 a member whose seat no longer counts), "…you can start." (the same
member, T279), "…you chair." (every chair's action), "…whose appeals you resolve.",
and "…among your own ratified reviews." (lodging an appeal). A panel id gets its own gate's sentence ("You can only
manage panels in your institution.", or the scheduling refusal). Only who may act at all is said before the lookup,
because it says nothing about the id: "Only trainees can lodge appeals.", "You are not allowed to manage committee
panels.", "You hold the Trainee role, so you cannot create or change a decision panel, including one that reviews you."
(T256, to someone who holds Trainee beside a role that manages panels), or T216's scheduling refusals. The seat refusals come after the one refusal,
and only to the seat's holder who can read the review: "You sit on this panel's appeal body but cannot resolve its
appeals now: …" (T237) and "You chair this panel but cannot take the chair's actions now: …" (T256). Since T279 a seat
whose holder may not sit no longer lets them read the review, so such a holder who reads it through no other role (a
coordinator of the panel's institution, say) is given the one refusal: the seat's sentence would tell them that the id
names a review of their panel. The review page's `#chair-cannot-act-note` is said to the chair only where they can read
it.

**The trainee's own reviews** (`/committee/my-reviews`; rewritten 2026-10-14, T366, flow 09, boards R3-1). The list
only: each review opens on their review's page (below). Newest first, by scheduled date, then review number, both
descending (F1), so one day's ties read the later review first. A hand-written `.clinic-table.clinic-table--stack
.clinic-table--stack-wide` (S8), captioned "Your committee reviews, newest first", `scope="col"` on its headers: Panel;
Period, the row's header (`th scope="row"`, D11), the period the review sat for over its evidence window
(`.period-window`, flow 08's: "2026 S2" over "2026-01-01 to 2026-12-31", T212); Type ("Formative check-in" for a formative review); State, a badge
(`ReviewSitting.StateBadge`, the review page's tint: Ratified and Closed green, Under appeal amber); Decision; and View,
an outline small link to `/committee/my-reviews/{id}` named by the review (`ReviewRowNames`, T239: "View the 2026 S2
review before Paed Annual Review Panel", the type added where two rows share a name, ", Pre-graduation"). Loading: the
header at once, a visually hidden status "Loading your committee reviews." and three row skeletons, no View. A failed
read is fixed words with Try again (T329). None yet: "No decisions yet".

**Their review's page** (`/committee/my-reviews/{id}`, `MyReview.razor`; T366, flow 09, boards R3-2, F8). Only the
review's own trainee reads it, and only once it is ratified, under appeal or closed, for every role
(`GetMyCommitteeReviewQuery`); anything else, an unknown id included, is flow 01's Page not found, drawn in place and
lighting nothing. An Administrator reads a review at `/committee/reviews/{id}`. Its h1, tab and crumb are the period and
the type, "2026 S2 annual progression review" (C6), its subtitle the panel; one column at every width
(`.review-page.my-review-page`): the header's facts in a compact `.detail-card` (`.detail-list`: Panel, Sits for,
Evidence window, Type, State as a badge), then **Decisions**, **Appeal**, **Agenda**, each an h2
(`.review-section-title`).

- **Decisions** is `DecisionHistory`, the committee page's history (below), newest first, with `ForTrainee`. A formative
  check-in records none: "No binding decision. A formative check-in records no decision and issues no STAR.", and it has
  no Appeal section and no agenda.
- **Appeal** lists their appeals (`ul.appeal-list` of `AppealEntry`, headed "Your appeal"). While the review is Ratified
  it carries the lodge block (`.lodge-block`, 48rem): "What happens next" (an h3) over a list naming who hears an
  appeal, the appeal body read for their Ratified review ("today, Thandi Zulu (chair) and John van Rensburg
  (external)"), what they may do (dismiss or remit, either final; D51), and every reader of the reason truly, the
  panel's institution by name; then "Why you are appealing", required, a textarea with no `maxlength` (a paste is never
  cut), its help "Up to 4,000 characters." and its counter, a second `.field-help` (§ Form system); then Lodge appeal.
  Pressed blank, "Give your reason for appealing." under the field, which takes the focus; over 4,000 characters, "Give
  your reason in 4,000 characters or fewer."; else `ConfirmDialog` as built, "Lodge your appeal?", its safe button Keep
  editing first, which returns the focus to Lodge appeal with the reason kept (F6). After the lodge, done or refused,
  the page reads the review again (S5): "Appeal lodged." heads the section in an `ActionResult` with the focus, the
  state Under appeal, their open entry, no form; a refusal in Wombat's words ("Only ratified reviews can be appealed.",
  a second tab, M3) in the same place. An unexpected failure is a fixed sentence, logged. Closed: "This review is closed
  and cannot be appealed again." under their entry. The lodge block and its dialog are drawn only for a holder of the
  Trainee role, as the lodge's handler demands (T403, flow 19, B2): a former trainee, whom the page admits since Q18,
  reads a Ratified review's Appeal section with "Only a registrar in training can lodge an appeal."
  (`p.muted.appeal-closed`, `#appeal-trainees-only`) in the block's place, and no form to be refused.
- **Agenda** is read-only: a `.clinic-table.agenda-table` captioned with the period ("The EPAs this review was there to
  decide for 2026 S2, and what the committee did with each."), three columns, EPA (the row header, code over title),
  Window and Outcome: the agenda's badge and under it "STAR #n. Level l." (with ", expires ‹date›" where it has one, T363)
  on a decided line (no download, Q6), or the decision's
  sentence about the EPAs not decided under "Not decided at this sitting" (T361, D53: no deferral). No actions.
- **Loading and failed** (S12): the header reads "Committee review", as flow 07's does; a visually hidden "Loading your
  review." and skeletons; a failure is flow 07's "The review could not be loaded. Nothing on it has changed." with Try
  again.

**The decision history and the appeal entry, on both review pages** (T366, contract § 1). `DecisionHistory`
(`Review/DecisionHistory.razor`, `.decision-history`) is flow 07's read branch, lifted: `DecisionForm` renders it on the
committee's page, and their page renders it with `ForTrainee`. Each decision a `.decision-record` (an h3, its outcome),
newest first, a hairline between two; one an appeal remitted says "Replaced on appeal by the decision above."
(`.decision-replaced`) with its own rationale and who sat; an entrustment-only one replaced on appeal is headed
"Entrustment decisions only, replaced on appeal", so two h3s never read the same. `AppealEntry`
(`Review/AppealEntry.razor`, `li.appeal-entry` in the page's `ul.appeal-list`) is one appeal: its h3 "Your appeal" on
their page, "Appeal by Nomsa Mahlangu" on the committee's (T308), with its badge (`BadgeFor.Appeal`); "Lodged
2026-10-13", then "· Resolved 2026-10-13 by Thandi Zulu" (C15), on the South African calendar; while open, "Heard by …"
naming the appeal body that can act, or nothing when nobody can (C12a); resolved, the outcome in a sentence, theirs
ending "and it is final"; then "Reason" and the reason, clamped to six lines (`-webkit-line-clamp` and `line-clamp`),
with "Show the whole reason" only when it overflows, measured after render by `js/review-appeal.js` (S10). Pressed, the
reason reads whole and takes the focus.

**Scheduling a review.** The form asks for the period the review sits for: a select of semesters around today, labelled
with the period itself, "2026 S2 · 1 Jul to 31 Dec 2026". Choosing one fills the evidence window, which stays editable,
from the start of the period's academic year to the period's end: 2026-01-01 to 2026-12-31 for 2026 S2, because the
annual EPAs a semester-2 sitting closes are judged on the whole year. Under the fields, a full-width section previews
the agenda. It says how many EPAs will be on it and which must be decided, lists the optional ones with their status,
says which EPAs another panel decides ("schedule them separately"), and says which are already decided in the window.
Only the opening sentences sit in a `role="status"` region (`#agenda-preview-summary`), so a screen reader hears what a
new choice changed, not every line again. Where a STAR already decided every EPA due, the opening sentence says so
itself ("Every EPA this panel decides that is due for 2026 S2 is already decided in its window…"), not that none is due,
since the note naming them is outside the live region (T215). The Trainee select offers exactly the trainees the
scheduling handler would accept on the chosen panel (T182), and the Panel select offers exactly the panels on which that
list is not empty (`ListDecisionPanelsQuery` with `ForScheduling`, T194): not a panel the caller sits on at another
institution, not a speciality panel of a speciality they do not administer, and not a panel whose only trainee in reach
is not a current trainee. The Trainee select, the Panel select and the handler all read one rule for who that is
(`TraineeScopeResolver.ResolveCurrentAsync` and its set form, T238): an active profile on an account that still holds
Trainee and that an administrator has not locked (T268; a lockout after wrong passwords, which lifts itself, does not
count). So an erased trainee's pseudonym, a trainee whose programme has ended, one who no longer holds Trainee and one
whose account an administrator has locked are offered nowhere, and a typed or crafted request for one gets the
scheduling refusal before anything is written (an Administrator is told "Only a trainee in a programme now can be put
before a panel…"). When it offers none, its help text says so: "No panel has a trainee you can schedule a review for. A
panel is listed once a trainee it reviews is in a programme you oversee."

**The panel form** (`/committee/panels/new`, T194). A new panel's Scope and Speciality selects offer what creating the
panel would accept from the caller, read from `GetDecisionPanelFormOptionsQuery`, never from roles: an institutional
administrator both scopes and the specialities their institution has adopted a curriculum in; a speciality or
sub-speciality administrator the Speciality scope and only those of their own specialities their institution has adopted
(T245); an Administrator both scopes and, once they have chosen the institution above, the specialities it has adopted
(the query asked again with `InstitutionId` whenever the institution changes, T245 review). A speciality chosen before the
institution changed that the institution now chosen has not adopted is unchosen. Adopted is one predicate
(`AdoptedSpecialities.IdsAt`), the one the institutional administrator's speciality list reads, asked at the panel's
institution, and panel create refuses any other speciality from everyone: "Your institution has adopted no curriculum in
this speciality, so a panel for it would have no trainee to review.", or to an Administrator "The institution you chose
has adopted no curriculum in this speciality, so a panel for it would have no trainee to review.", which the form,
offering none, never draws. So that a speciality is not simply missing, the Speciality select's help text says why: "The
panel runs at your institution. Only the specialities it has adopted a curriculum in are listed."; to an Administrator
"Choose the institution first: only the specialities it has adopted a curriculum in are listed." until they have, then
"Only the specialities the chosen institution has adopted a curriculum in are listed." Speciality is selected first where
it is offered, and where one speciality is offered it is chosen already (T364, step 2.21). Scope is radios
(`fieldset.form-group.choice-row`, "Institution", "Speciality"); where only one scope is offered it is said as text
(`dl.form-group`, its value `.readonly-value`) with why ("A sub-speciality administrator creates Speciality-scoped panels
for the speciality of the sub-speciality."). Where nothing is offered, the page shows no form: an info `Alert`
(`#panel-none-creatable`) says that they cannot create a panel, and who can: "…A speciality or sub-speciality
administrator creates the panels of the speciality administered, at the administrator's own institution, once that
institution has adopted a curriculum in the speciality. An institutional administrator creates the institution's
panels.", with "Go to Decision panels". The
seat picker (§ Form system) and the Chair select offer exactly the people the panel may seat,
`ListPanelMemberCandidatesQuery` by `PanelSeat`, the rule panel create and update enforce: active committee members at
the panel's institution who do not hold Trainee (T165, T237). A stored member who can no longer sit is in no control and
is not sent back (round 3 M6): a warning `Alert` with `role="alert"` (`#panel-cannot-sit`) at the top of Who sits on it
names them as stored ("Sarah Botha can no longer sit on this panel, so is not listed below: only an active committee
member at its institution who is not a trainee can. Saving takes Sarah Botha off the panel."). After Save panel the
panel is read again, so the warning is the saved panel's (C12, T260), and the result says who went: "Panel members
updated. Sarah Botha is off the panel. Thandi Zulu chairs, with 1 member and 1 external member.". A stored chair who
cannot sit leaves the Chair select on "Choose a chair", so the form is not sent until another chair is chosen. Choosing
as chair someone already seated takes them out of that seat (T257), and a polite line under the Chair select says so
("Priya Naidoo is the chair now, so is no longer seated as a member."): a `role="status"` region (`#panel-chair-note`,
`.muted`) present before any chair is chosen, which the select names with `aria-describedby` after its help while the
line says something. Choosing another chair, or none, puts the chair before back in the seat choosing them took them
from, and the line says that too, after what the new choice took, if anything ("Priya Naidoo is seated as a member
again."). So a chair chosen by mistake takes nobody off, nor does moving down the Chair select with the arrow keys, which
in Chrome and Edge on Windows chooses each person passed. The line is emptied when a choice takes nobody off and puts
nobody back, when the institution changes, when the panel is read again, and when the save succeeds; after any of these
nobody is put back.

**The panel form's refusals** (T364, C7, T324; round 3 S4). The fields a save would be refused for are said before
anything is sent: "Give the panel a name.", "Choose an institution.", "Choose a speciality." (the create validator's own
words, `CreateDecisionPanelCommandValidator`, which also refuses each on its own field) and "Choose a chair.". A refusal
is a summary at the form's top (`#panel-refusal`, `.validation-summary-errors`, `role="alert"`), which takes the focus:
"The panel was not created." (or "The panel's members were not saved.") "Everything you chose is kept below.", then one
line a field, "Panel name: Give the panel a name.", each a link that moves the focus to its control without navigating.
Each field shows its message under it, and Blazor's inputs mark themselves `.invalid` with `aria-invalid` from the form's
`EditContext`. A handler's own sentence is a line with no field (a member who may not sit, an unadopted speciality); an
unexpected failure is "The panel could not be saved just now. Nothing has changed. Try again, or come back in a few
minutes.", the failure logged (T338).

**Nobody who holds Trainee administers a panel** (T256). Panel create and update refuse someone who holds Trainee beside
a role that manages panels (the Administrator's included, T185's rung) before anything is read, the panel's read gives
them nothing, and the pickers offer them nobody: a trainee does not choose who sits on their review. So the panel form,
for a new panel (`/committee/panels/new`) and an existing one (`/committee/panels/{id}`) alike, reads
`GetDecisionPanelFormOptionsQuery` first and, where its `TraineeNote` is set, shows no form and nothing about the panel: the rule is said first (round 3 S1), an info `Alert` (`#panel-trainee-note`) "You hold the
Trainee role, so you cannot create or change a decision panel, including one that reviews you.", with "Go to Decision
panels"; the h1 stays "New panel" or "Decision panel". The panel list (`/committee/panels`) offers **New panel** only when creating a panel would be
accepted (`MayCreateAny`) and **Edit** only on a row whose form would open (`DecisionPanelSummaryDto.CallerMayManage`,
the rule panel update and the form's read demand), so a committee member, a coordinator, or a speciality administrator
looking at another speciality's panel is offered neither either. To someone who holds Trainee beside a role that manages
panels it also says why, in a standing info `Alert` (no role) above the list (`#panels-trainee-note`), with the same
sentence; the list of panels stays in view. A manager who may create no panel and holds no
Trainee is told why New panel is missing, in the new-panel page's words (`#panels-none-creatable`, T260); a coordinator or
a committee member, who manages none, is not. Its empty card says "Create a panel before scheduling reviews." only to
someone who may create one; otherwise "No decision panel runs at your institution yet.", or to a global Administrator,
who lists the institution they chose (§ Page-level patterns, Decision panels), "No decision panel runs at Kgosi Kgari
Teaching Hospital yet."

**Nobody who holds Trainee administers a user, and nobody changes their own account** (T278). Every Users read and
command refuses someone who holds Trainee beside a role that administers users (the Administrator's included, T185's
rung) before anything is looked up (`UserAdministrationRules.DemandUserAdministration`), and both Users pages ask the
same rule before they send anything (`TraineeNoteOnUserPages`, read off `MayAdministerUsers`, so page and handler cannot
drift). Such a caller is shown no table, filter, name or button, only a standing info `Alert` (no role) saying "You hold
the Trainee role, so you cannot view or change user accounts, including your own.": `#users-trainee-note` on the list
(`/admin/users`), `#user-trainee-note` on the user page (`/admin/users/{id}`), which is titled "User". Neither page then
has a subtitle: theirs promise roles, passwords, lockout and access, which is what the page withholds. Nobody, the
Administrator included, changes their own roles, lockout or password there (`UserAdministrationRules.IsCaller`, refused
by `DemandNotCaller` before the lookup). On the caller's own account the user page lists their roles with no Remove (and
no "System-managed", which means something else), shows no Add role, Reset password or Lockout card, and says why in a
standing info `Alert` (`#user-own-account-note`) that ends in a link, "Change your password", to
`/account/change-password`, which asks for the current password. Its subtitle reads "Your own account's summary, roles
and pending invitations.". Revoking the pending invitations to their own email is still offered: an invitation to an
email that has an account cannot be accepted. Both pages show a refusal through `RefusalText`, and a failure in fixed words (T399).

**Trainee is system-managed on the user page, as PendingTrainee is** (T303). Admission (`AdmitTrainee`) grants it, with
the profile and the adoption pin, and Mark complete (`CompleteTraineeProfile`) takes it away, so Add role never offers
it (`UserAdministrationRules.AssignableRoles`: InstitutionalAdmin to Assessor) and a held Trainee reads "System-managed"
with no Remove. The Add role field's help text (`TraineeRoleNotOffered`, named by the select's `aria-describedby`) says
where a registrar is made a trainee: Trainees, "Admit…" (T373; "Admit to curriculum" until then). Add role and Remove role refuse Trainee before the
user is looked up (`DemandAssignableRole`, `TraineeRoleByAdmissionOnly`). An existing account with no running programme and no Trainee or Pending
trainee role (a former trainee, or staff starting a programme; D61, T374) has, under Roles and scope, an outline link
"Admit to a programme…" (`graduation-cap`, named "Admit ‹name› to a programme", `UserDetailDto.MayAdmitToProgramme`) to
Admit ‹name›; never on the caller's own page. Add role records the role as given by hand, so an institutional sign-in
whose groups stop naming it does not take it away (T377).

**Who is offered scheduling** (T216). The page reads it from `GetCommitteeReviewsAccessQuery`, never from the caller's
roles: `MaySchedule` is the rule the scheduling command and the agenda preview demand first. A caller it refuses, a
committee member or anyone who also holds Trainee, is not offered "Schedule review", and a link that names a panel
opens no form (only a typed or saved one: Decisions due gives such a caller no Schedule link). The subtitle then reads "Open existing
committee reviews.". Someone who holds Trainee, whatever other role admits them, the Administrator's included (T185's
trainee rung), is also listed no review, their own included, so the list's empty card says why: its title is "No
reviews to show", its body is the query's `TraineeNote` ("You hold the Trainee role, so you cannot schedule a committee
review or preview its agenda, and this page lists no one's reviews. Your own are on My committee reviews once they are
ratified.", or, beside a committee member's role alone, "…so this page lists no one's committee reviews…"), and its
action is a `.btn-outline` link, "Open My committee reviews". A committee member who holds no Trainee role keeps the
list of their panels' reviews; their empty card says those appear once they are scheduled.

**Who is listed which reviews** (T218). The list is exactly the reviews whose Open link will open, by the review's own
read ladder in its set form (`CommitteeDecisionAuthorization.ReadableReviewsAsync`, which the review page and every
sibling read demand through `DemandReviewAccessAsync`): a coordinator or institutional administrator every review a panel
of their institution holds; a speciality or sub-speciality administrator the reviews of their own speciality's or
sub-speciality's trainees at their institution (T182's scope, read back); a committee member the reviews of the panels
they sit on, wherever; a global Administrator every review. Someone who holds Trainee is listed none (above), not even
their own ratified review, which opens for them and is on My committee reviews: the one place the list is narrower than
the review. So a scheduler finds the review they have just scheduled, and the Decisions due page links a review exactly
where it would open. A speciality administrator's reach follows the trainee's programme now, as every read about the
trainee does, not the programme they were reviewed in: when a trainee moves from Surgery to Paediatrics at the same
institution, their earlier reviews there pass to the Paediatrics administrator and leave the Surgery one
(`CommitteeDecisionAuthorization.InSchedulingReach` says why the review is not stamped instead). The list's empty card
never says that no review exists, since reviews out of the caller's reach may, and does not say which reviews are in
reach, which differs by role: to a caller who may schedule, its title is "No reviews yet" and its body "The reviews you
can open appear here once they are scheduled. Use Schedule review to put a trainee before a panel." It never says
"Schedule the first committee review".

**Entrustment-only reviews** (T131 slice 5). A semester-1 sitting may decide entrustment only: its decision is the STARs
staged at it, and it records no progression category. The semester-2 sitting always decides progression. Every page says so in the same words, built in C#
(`CommitteeDecisionWording`, which the portfolio PDF shares):

- **The type** reads "Annual progression review", "Pre-graduation review" or "Entrustment-only review" on the review
  card, and "Annual progression", "Pre-graduation" or "Entrustment only" in a list column.
- **The outcome** of a recorded decision is its category in words ("Satisfactory with Observations"), never the enum's
  name. An entrustment-only review's reads "Entrustment decisions only": as the decision's heading on the review page,
  in the Decision column of the schedule and of the trainee's reviews, as the heading of the trainee's current decision,
  and on the portfolio PDF's Decision line. It never reads "Pending" once the decision is recorded.
- **The Decision section** of an entrustment-only review has no Category field. In its place, above the form, a
  `.muted` paragraph (`#entrustment-only-note`) says the decision is the entrustment decisions staged above (the form
  sits under the agenda; once the decision is recorded and rises above the agenda, "staged on the agenda below") and
  records no progression category; once the review is ratified it says instead that the decision is the entrustment
  decisions the review issued, each named on its agenda. Rationale, the sentence about the EPAs not decided, conditions
  and who was present are asked as on any review, and the record reads "Entrustment decisions only". Recording needs at least one
  staged decision (E4): while nothing is staged, Record decision… stays reachable, `aria-disabled` with "This review
  decides entrustment only, so stage at least one decision before recording it." beside it (`#record-reason`), and the
  handler refuses with the same words.
- **Every category select opens on "Select a category…"**, the first-time decision's as well as a remitted appeal's
  replacement, so the page never shows a category the chair did not choose. Leaving it there on a progression review is
  refused by the handler, whose reason the page shows ("… records a progression category. Choose one.").
- **The appeal's Outcome select opens on "Select an outcome…"** by the same rule (T307): resolving closes the review for
  good, so the form never offers an outcome nobody chose. Resolve appeal with none chosen is refused on the page, with
  "Choose an outcome." under the select (`#appeal-outcome-message`, which the select names after its help), the focus
  moves to the select, and nothing is sent. Each option is the outcome in words with what it does to the decision,
  "Dismissed: the decision stands" and "Remitted: the appeal body replaces the decision"
  (`CommitteeDecisionWording.AppealOutcomeLabel`), never the enum's name, and the help text says what each does and that
  either closes the review (D51: there is no Upheld).
- **A remitted appeal's replacement records conditions** (T307), as the Decision form's does: an optional "Replacement
  conditions" box (`#appeal-conditions`) after Replacement rationale, on a progression and an entrustment-only review
  alike, shown on the replacement's card as "Conditions: …". What was typed for a replacement is sent only with
  Remitted: a resolver who turns back to Dismissed sends no category, rationale, conditions or attendance.
- **A remitted appeal** on an entrustment-only review has no Replacement category either. A `.muted` line
  (`#remit-entrustment-only-note`) says why, and says what the remit does not do: the replacement changes no entrustment
  decision, the STARs the review issued stand, and one is changed by revoking it and re-deciding the EPA at a new review.
- **The trainee's reviews** (their review's page since T366, flow 09). Under the heading of each of an entrustment-only
  review's decisions (`DecisionHistory` with `ForTrainee`), a `.decision-note` says "This review decided entrustment
  only, so it records no progression outcome."; under the current decision it adds, when an appeal remitted it, that the
  decision is the appeal body's and the review's STARs stand unless one is revoked, and "What it decided on each EPA is
  on its agenda below." when the agenda is shown. The replaced decision is headed "Entrustment decisions only, replaced
  on appeal". The header's facts name the type.
- **Scheduling.** The Review type select offers only the types the handler accepts for the period
  (`CommitteeReviewTypes.Allowed`): all three in semester 1 and the two progression types in semester 2, whichever panel
  is chosen. The semester-1 help text says when to choose entrustment-only (the sitting decides STARs, not progression)
  and that the semester-2 sitting always decides progression; it does not say semester 1 never does. Choosing a period
  keeps the chosen type while the period allows it, and takes the default otherwise. Where the panel decides no EPA on
  the trainee's curriculum (one with no EPA on it), the agenda preview says so first, since an entrustment-only review
  there is refused.

**Decisions due** (T131 slice 6; T364, flow 08, boards R2-3). `/committee/decisions-due` is a list page for the roles
that schedule reviews (Coordinator, InstitutionalAdmin, SpecialityAdmin, SubSpecialityAdmin, Administrator). It lists, per
current trainee the caller administers or coordinates at their institution (an active profile on an account that still
holds Trainee and that an administrator has not locked, the rule scheduling reads, T238, T268), each EPA due for an
entrustment decision in a period and where the decision stands, so every Schedule link it offers is one the scheduling
handler accepts. Every sentence is built in C# (`DecisionsDueText`). A caller who also holds Trainee is shown nobody's
decisions, whatever other role admits them (T185's trainee rung): the page shows its empty card. The page is wrapped in
`.committee-calendar`, as the other four committee-calendar pages are, so its phone rules reach no other page.

- **The opening**: the PageHeader's subtitle ("What the committee must decide, per registrar and per EPA, and where each
  decision stands.", no "each semester": the annual EPAs are decided once a year, S4), then a `.muted` sentence
  (`#due-intro`) naming the period, how many trainees and where, and what Missed means.
- **Filters**, applied with Show (§ List page, F2): Institution (an Administrator only, who belongs to none: nothing is
  read until one is chosen and shown, and `#due-choose-institution` says so; a failed institution list says so in fixed
  words with Try again, T338), Period (the six of `CommitteeReviewPeriods.Around`, the current one by default; F6's
  help line went with T429),
  Trainee ("Every trainee", then the current trainees in the caller's reach, by surname, Q2), Status ("Outstanding: not
  yet decided" by default, then "Every status", then each status, in the order the page has always given them), and EPA.
  The address carries them (`?institution=&period=2026-1&trainee=&status=&epa=`). Institution and Period choose what is
  read; Trainee, Status and EPA narrow it, and Clear filters drops those three and keeps the other two.
- **By EPA** (`section.list-section`, `h2` "By EPA", "The filters above do not narrow these counts."): `.rung-legend`'s
  fold, shut by default, its summary "Counts for the 15 EPAs due in 2026 S2" with Show / Hide (`.fold-show` /
  `.fold-hide`), 44px at every width. Inside it a `.table-container` (`tabindex="0"`, `role="region"`, named "By EPA, 2026
  S2, scrollable") holds an eight-column `.clinic-table--stack.clinic-table--stack-wide`: EPA (the row header), Due,
  Decided, Scheduled, Not decided, To schedule, Missed and Optional, each count `data-label`led. Its caption says what the
  last three count ("Optional: a partial period, not yet assessed, or decided as opportunity allows.", T432). It is the
  whole period at a glance (M3).
- **The Decisions heading** (`h2#due-list-heading`, `tabindex="-1"`) says the page while there is more than one
  ("Decisions, page 2 of 4", `.list-section-page`), and takes the focus after Show and after a page turn (C9, T264). Under
  it the count (`#due-count.list-section-count`, `role="status"`): "75 of 75 decisions due in 2026 S2 shown.", then what
  narrows it, where anything does ("15 of 75 … shown: Lerato Molefe, every status."; "5 of 75 … shown: Not scheduled,
  PAED-004.").
- **The trainee line** (`.trainee-line`, C2), above the list while one trainee is filtered: the trainee's one seat (one
  committee decides every EPA, T431), for the panel their rows name for Schedule, read by the scheduling handler's seat
  rule (`CommitteeReviewSeats`): "Review #1 (annual progression) holds 2026 S2 before Paed Annual Review Panel, scheduled
  on 2026-10-12." with "Open review #1", or "No open review holds 2026 S2." with "Schedule a review" (filled through
  `ReviewLinks.Schedule`). Each open formative check-in for the period has a line of its
  own: "Formative check-in #6 is open: it takes no seat." with "Open check-in #6", named "Open check-in #6 of Sipho
  Ndlovu" (S7). Below 641px each line's link is a 44px row of its own.
- **The list**: a `.clinic-table--stack` (stacked below 641px) of five columns: EPA (the row header), Trainee (left out
  while one trainee is filtered), Window ("2026 S1", or "2026" for an annual EPA), Status, and a visually hidden
  "Actions". Rows run by trainee surname, then EPA code (S4). Its caption says what it holds: "Decisions due in 2026 S2, by
  trainee then EPA"; "Decisions due in 2026 S2: Not scheduled, PAED-004"; "Lerato Molefe's decisions due in 2026 S2,
  every status, by EPA". The status cell (`.status-cell`) holds the badge over a sentence saying what it means: the STAR
  and review for a decision, the open review holding it and the panel it sits before (T259), the review that left it not
  decided, or why it is optional; the review it names is a link where the caller may open it (C3). `PagerControls` pages
  it, 20 rows to start, its select labelled "Decisions per page" (T280) and the pager named "Decisions, pages". When the
  filters leave nothing, the card says "No decision matches these filters.", what was asked ("Missed only, every trainee,
  every EPA."), and Clear filters.
- **One action a row** (C3). Decided: "Decided: nothing to schedule". Scheduled: "Open review #N", where the caller may
  open it. A row whose seat an open binding review already holds (one per trainee, period and institution): "Open review #N" for that review, since Schedule would be refused; its sentence ends "Review #N
  is open for 2026 S2 before Second CCC: decide it there, or ratify that review before scheduling another.", naming the
  panel the holding review sits before. Any other row: Schedule, to `ReviewLinks.Schedule` with the panel the EPA routes
  to for the trainee, the trainee, **the row's own period, an ended one included, for an annual EPA too** (F1: a sitting
  for a later period plans only its own windows, so it never decides what this one missed), and this page's address with
  its filters to return to. Its name is "Schedule a review of Anele Dlamini for PAED-001 before Paed Annual Review Panel",
  with ", for 2026 S1" once the period has ended. The schedule page takes each value only where it offers it, so the link
  authorizes nothing. Where no action can be offered the cell says why ("No panel you can schedule before decides it.").
  There is no deferral (D53): nothing on an open review is reinstated.
- **States**: while it reads, the header, the form and the two section headings at once, skeletons under them, and no
  Schedule or Open review (C11, T329); an unexpected failure is "Could not load Decisions due. Nothing has changed. Try
  again, or come back in a few minutes." with Try again (T338), whose answer's Decisions heading takes the focus, while a
  handler's own refusal still shows in its words (S4); nothing due is the empty card ("Nothing due for 2026 S2"), with the
  form still standing so another period can be read.

| Status | Badge |
|---|---|
| Decided | `badge-completed` |
| Not decided | `badge-accepted` |
| Scheduled (grey, as a scheduled review is on Committee reviews: S7), Not scheduled, Due by year end, Partial period, Not yet assessed (T432), As opportunity allows | `badge-draft` |
| Missed, Revoked: re-decide | `badge-declined` |

Decided means a STAR from a sitting for a period in the window that still decides it, whether or not an agenda line
records it: Active; Expired, since expiry is informational (Decision 10); or Superseded, by a STAR from another window or
by one that decides this window in turn. A revoked one reads "Revoked: re-decide", and so does one superseded inside the
window by a STAR since revoked. Not decided ("Not decided at review #N. A later sitting for 2026 S2 plans it again.")
holds only while no later sitting has decided the EPA since, in sitting order (the period a review sat for, then the
order reviews were scheduled in), so a Not decided that a later, since-revoked decision overtook reads "Revoked:
re-decide". It shows only when the line was due at that sitting or its window has ended (E3), so an EPA decided as
opportunity allows and left unstaged reads Not decided once its window ends. Missed is computed when the page is read, as on the agenda: the window has
ended with nothing decided or on an open review's agenda, and an EPA decided as opportunity allows, or in a
partial period, is never missed. Nor is one whose window ends before the trainee's six full months of training are
complete (T432; T430, the College's answer to § 3F question 4; `TrainingMonths.SixFullMonthsByEndOf`, read on the
programme start the planner reads): where no STAR, open agenda, Not decided or revocation says otherwise it reads "Not
yet assessed", grey, with "The trainee starts being assessed at the first sitting after 2026-07-14: six months of
training, as the College requires. Optional in 2026 S1, never missed.", the scheduling preview's words (T430), whether
the window has ended or not; once that day has passed, "Not assessed in 2026 S1: the College assesses a trainee only after
six months of training, which ended on 2026-07-14, after 2026 S1 closed. Optional, never missed." It never lapses into
Missed: the window's EPAs were never due. By EPA counts it as Optional. A start on 15 January reads so for semester 1, which ends
on 30 June; a start on 1 January completes its months on 30 June, and its semester 1 can be missed. The agenda planner, its "routed elsewhere" list and its "Already decided in this
window" sentence read the same rule (`CommitteeAgendaStatus.IsDecided`), so a sitting never plans as due an EPA this page
calls decided (T215). An open review's own lines are read against it too, so a line this page calls decided reads
"Decided elsewhere" on the review and never holds back its Record or Ratify; and "Revoked: re-decide" is
`CommitteeAgendaStatus.HasLostItsDecision`, the predicate a review in progress names an EPA off its agenda by (T235).

## Status dots

**Retired** (2026-11-11, T400, flow 18, S5). Home's System health drew three dots, its only users; a state is now a word
on a badge (`.health-line`, § Dashboard page; T327: never a state said by colour alone). `.status-dot` and its three
states are gone from `app.css`, and their contrast row from § Design tokens.

## Pager

```css
.pager                 /* flex, gap 1rem, margin-top 1rem */
.pager-info            /* muted, .9rem — "Showing 1–20 of 137" */
.pager-actions         /* flex, gap .5rem — prev/next buttons */
.pager-page-size       /* inline-flex, gap .4rem — "Per page: [20]" */
.pager-page-size-label /* muted, .85rem */
.pager-page-size-select/* width auto, compact */
```

`PagerControls.razor` is the one component for pagination. Use it on every list that can grow.
- **Words.** "Showing 1–20 of 137", the range with an en dash; "Per page:" over 10, 20, 50 or 100 (T350 build review,
  D1). The page-size select is named by a real `<label>`; a page gives it its list's words with `PageSizeLabel`
  ("Decisions per page" on Decisions due; T280, T364).
- **Its ends.** Previous on the first page and Next on the last are `aria-disabled="true"`, never `disabled`: the pressed
  button keeps its place and its focus, and a press there sends nothing (T350, C10 f).
- **The focus is the page's job.** After a page turn the page focuses its list's heading, which says which list turned
  and, where the list has more than one page, which page it is on ("Decisions, page 2 of 4", `.list-section-page`; T364,
  C9, T264).
  A change of page size leaves the focus on the select (Chrome and Edge fire `change` on every arrow of a closed
  select). A page turn whose read fails focuses the failure (`StatePanel.FocusFailureAfterRender`) (T350 build review,
  A1, A3).
- **Run history and the audit log** (2026-11-11, T400, flow 18, M2, N1): `PagerControls` in its own order (info, Previous
  and Next, Per page), 50 a page, drawn whenever the list has a row (Run history's "Showing 1–21 of 21"); a page turn goes
  to the page's own address and focuses the list's `h2.list-section-title` ("Runs", "Actions"), and Show focuses the count
  line under it (`p[tabindex="-1"]`, no live region, N2). Lane C builds the audit log's to the same rule.
- **When a list draws it** (T390). A list that draws it only when it can page asks `PagerControls.Drawn(TotalCount)`:
  whenever the rows run past the smallest size the select offers (10), never past the chosen size. Judged against the
  chosen size, a size that held every row (50 or 100 of 50) took the pager away, and with it the select that could make
  the size smaller again. My activities, Assessors, Users, Completed and closed, and Data rights requests follow it; Run
  history and the audit log draw theirs whenever there is a row.
- **Its name.** Given `Label`, the pager is a `nav` landmark by that name: the Activity inbox's is "Decided by you,
  pages"; Decisions due's is "Decisions, pages" (T364). Without one it is a plain block, as on My activities (D2).

## The reconnect dialog and the error bar

2026-09-27, T335, flow 01: round 3's `R2-Reconnect`, `R2-Reconnect-Narrow`, `R2-ErrorBar` and `R2-ErrorBar-Narrow`
(`design/flows/01-shell/round-3/`), the round-2 review's S18, S19 and D7, and T330. What the Blazor runtime does was read
in the source of the `blazor.web.js` the app serves (10.0.12: `UserSpecifiedDisplay`, `DefaultReconnectionHandler`,
`BootErrors`). `Design/ReconnectModalTests` and `Design/ErrorBarTests` hold that file to the names both are built on, so a
runtime that changes them fails the suite.

### The reconnect dialog

`Components/Layout/ReconnectModal.razor`, `.razor.css` and `.razor.js`; `App.razor` renders it, statically, on every page.
The runtime finds it by its id, `components-reconnect-modal`. As the connection drops it puts a class on it for the state
and raises `components-reconnect-state-changed`: `show`, then `retrying` once a second while it counts down to its next
attempt (`detail.secondsToNextAttempt`) and once with 0 as the attempt starts, and at the end `hide`, `failed` or
`rejected`; or `show` and at once `paused`. By default it makes 30 attempts: ten at once, ten 5 s apart, ten 30 s apart.
It opens nothing and, with this dialog in the page, never reloads by itself; the script does both.

| State | When | Heading and icon | Sentence | Button | Role |
|---|---|---|---|---|---|
| Rejoining | `-show`; also the runtime's first ten attempts, made at once | Reconnecting, loader-circle turning | "The connection to Wombat dropped. Reconnecting now.", and the bar | none | dialog |
| Retrying | `-show -retrying`: from the second attempt that has to wait its turn | Could not reconnect, clock | One line, which `data-attempt` picks: `"waiting"`, the count to the next attempt, "Trying again in N seconds." (the script writes N a second at a time; "1 second"); `"started"`, "Trying again now.", and the bar | none | dialog |
| Failed | `-failed`: the attempts are spent | Connection lost, circle-alert | "Wombat cannot be reached. Try again when your connection is back. If the page cannot be restored, it reloads, and anything not yet saved on it is lost." | Try again (refresh-cw): the template's `retry()` | alertdialog |
| Paused | `-paused`: `Blazor.pauseCircuit()` | Page paused, pause | "This page is paused. Resume to carry on." | Resume: `resume()` | dialog |
| Resume failed | `-resume-failed`, put on by the script when `resume()` cannot reach the server | Could not resume, circle-alert | Failed's sentence | Try again (refresh-cw): `resume()` | alertdialog |
| Rejected | `-rejected`: the server answered but holds neither the circuit nor a state to resume it from | Reloading, loader-circle turning | "Reloading the page…" | none | dialog |

- **One state at a time.** Each state is its own element, carrying one `-visible` class, and the stylesheet shows it under
  one rule. The runtime adds `-retrying` beside `-show` and never takes `-show` away while it retries, so a rule under
  `-retrying` hides the first attempt's state (T330: before it, "Rejoining the server..." stood above the retry's line).
  `ReconnectModalTests` evaluates the rules on the served markup for every class the runtime sets, down to the line and
  the bar each shows.
- **Could not reconnect is one state, its line replaced** (2026-09-27, T335, flow 01; R2-Reconnect's states 2 and 3,
  "The same line, replaced when the attempt starts"). The script sets `data-attempt` on every `retrying` event:
  `"waiting"` while the runtime counts down, `"started"` as the attempt starts. It picks the state's line
  (`data-reconnect-line`), not the state: the count, or "Trying again now." and the bar, in the one sentence the dialog is
  described by. Until then waiting and started were two elements, each with its own "Could not reconnect", and since the
  focus follows the shown state's heading (below), in an outage it moved between the two on every attempt and a screen
  reader read the heading again every few seconds. Now the heading keeps the focus from the first retry to the last;
  `ReconnectModalTests` holds that waiting, started and waiting again show one and the same element.
- **No "Try now".** The runtime has no call that skips its countdown, and `Blazor.reconnect()` from a button would race
  the attempt it makes itself. `Blazor.reconnect()` runs only under Connection lost's Try again.
- **What the buttons call.** `Blazor.reconnect()` resolves true once reconnected, false when the server answers but no
  longer holds the circuit, and throws when the server cannot be reached. `Blazor.resumeCircuit()` resolves true once it
  has started a new circuit from the state the server kept, and false when there is none; it throws when the server
  cannot be reached. So Try again reconnects, else resumes, else reloads, and on a throw stays on Connection lost and
  tries again when the tab is next shown, as the template does. Resume resumes, else reloads, and on a throw moves to
  Could not resume. A reload shows Reloading first.
- **The buttons** are `.btn .btn-primary`, found by `data-reconnect-action` (`retry` or `resume`). While an attempt runs
  the button carries `aria-disabled="true"` and a second press sends nothing (§ Button system). If its state has gone
  when the attempt ends, the focus moves to the button of the state that took its place (Resume, then Could not
  resume's Try again).
- **Focus, name and role.** The heading (`tabindex="-1"`, no ring) takes the focus when the dialog opens, and again
  whenever the shown state does not hold the focus (2026-09-27, T335, flow 01; the review of the t335 branch): as the
  runtime begins to retry, Reconnecting hides, and a hidden element's focus falls to the body inside the modal, where
  Connection lost, an alertdialog, never took it. So each move to a new state's element moves the focus to its heading,
  and its sentence is still said by the live region, since a move inside the dialog reads the heading alone. A new
  attempt is not a new state: Could not reconnect's line changes under a heading that keeps the focus. The dialog
  is named by the shown state's heading and described by its sentence, and its role is `alertdialog` for Connection lost
  and Could not resume, the `<dialog>`'s own elsewhere. The script sets all three after each event and any the runtime
  raises with it, before it moves the focus, so Paused, which follows `show` at once, is the state that takes the focus.
  A button's own state going while its attempt runs still hands the focus on to the button that took its place (below).
- **The live region.** One `aria-live="polite"` region, inside the dialog: while it is modal the page behind it is inert,
  and so is any live region there. It is written only when the state changes, with that state's sentence
  (`data-announce`) and never the count; Could not reconnect's two lines are one sentence to it, "Could not reconnect.
  Trying again.", so each attempt does not repeat it. As
  the dialog opens it stays silent, since the focused heading reads the name and the description.
- **It cannot be dismissed.** Esc is refused: nothing behind it answers until the connection is back.
- **The look.** A native `<dialog>` opened modal, on `--scrim`. 400px wide (`25rem`), and never closer than
  `--space-md` to the screen's sides, so 358px at 390. `--radius-xl`, `--shadow-dialog`, padding `--space-lg` (1.25rem
  below 641px), and 12.5rem high at least from 641px, so it does not jump between states. The heading is 1.25rem, with a
  20px Lucide icon: loader-circle and pause in `--secondary-color`, clock in `--warning-color`, circle-alert in
  `--danger-color`. The bar is 4px, `--secondary-color` running on a `--header-bg` track. The button sits at the right;
  below 641px it fills the dialog's width at 44px. The icons are inlined (§ Icons).
- **Motion.** It arrives after 0.3s, so a connection that drops and comes straight back shows nothing, then slides up and
  fades in. Under `prefers-reduced-motion: reduce` the spinner, the bar, the slide and the fade stop, and the words carry
  the state. The dialog is opaque at rest: only its animation starts it transparent, so with the animations off it is
  still there (the template's started at opacity 0).

### The error bar

`#blazor-error-ui`, at the foot of `MainLayout.razor`; its rules are in `MainLayout.razor.css`. The runtime shows it when a
page's circuit fails (an exception in a component, or a connection that cannot start) by setting an inline
`display: block` on it, and wires its buttons by their classes: `.reload` reloads the page and `.dismiss` hides the bar.
Both are `onclick` properties set from the runtime's own script, so the CSP has nothing to refuse, and they work on a
`<button>` as on the template's link.

- **Markup.** `<div id="blazor-error-ui" role="alert" data-nosnippet>`, outside the layout's `AuthorizeView`, so on every
  page, holding one `.error-bar-row`: a 20px triangle-alert icon, `<p class="error-bar-text">` "This page no longer
  responds; copy anything you need, then reload.", `<button class="btn btn-sm btn-primary reload">` Reload with the
  refresh-cw icon and `<button class="btn btn-sm btn-outline dismiss">` Dismiss with the x icon (R2-ErrorBar; the icons
  carry `.error-bar-button-icon`; 2026-09-27, T335, flow 01, the review of the t335 branch). The row is on the wrapper
  because the runtime's inline `display: block` on the outer element would beat a flex row there. No reference (D7): a
  per-circuit reference is new code, for a later task.
- **The look.** Fixed at the foot, `--warning-bg` with a 3px `--warning-color` top edge, `--shadow-bar`, `--text-color`,
  the icon in `--warning-color`. From 641px it starts beside the 250px sidebar, with the page's own gutters (32px left,
  24px right), its buttons small. Below 641px the sentence comes first, then Reload and Dismiss side by side, each half
  the row at 44px, at a full button's 0.95rem and without their icons (R2-ErrorBar-Narrow).
- `Design/ErrorBarTests` renders `MainLayout`, signed in and signed out, and reads the bar from it (until the review it
  read the source, on the claim that the layout could not be rendered there).
- `.reload` and `.dismiss` are the runtime's classes and nothing styles them (§ Non-negotiables); the buttons look like
  buttons by `.btn`.

## Accessibility

- Every form field has a `<label for="…">` tying to the input's `id`.
- A field's help text has an id, and its input names it with `aria-describedby`, help first (§ Form system, T193).
- A sign-in field says what it holds: the email is `autocomplete="username"` and the password
  `autocomplete="current-password"`. A password being set is `autocomplete="new-password"`: register, change password,
  and an administrator's reset, where the browser would otherwise offer the administrator's own password (T193).
- A refused sign-in takes the focus itself as the page reloads (`tabindex="-1"` + `autofocus`), and the
  email and password fields name it with `aria-describedby`; a refused link does the same, named by the password field
  (2026-09-28, T339, flow 02, C6; until then the field took the focus and the alert was read with it). A notice on the
  sign-in page follows the focus rule in § Account / auth page. A refused password change takes the focus as the page
  reloads, and the field it concerns names its own message and the refusal (T265; T339). A refused registration is
  named by each of its four fields, and the page reloads with the focus in the first name (T285).
- Required fields show a visual `*` plus `aria-required="true"`, **except on flow 02's account forms** (sign in, link,
  change password, My account's name, the Remove dialog; 2026-09-28, T339, R3-Spec § Accessibility): every field on them
  is required, so a mark on each tells nothing; `required` exposes it to assistive technology, and the browser's own
  check names a blank field.
- `.visually-hidden` is available for screen-reader-only copy.
- **A filter's count is announced** (2026-10-14, T366, flow 09, S11): a list applied with Show carries a visually
  hidden `role="status"`, present from the first render, which says "3 shown" once Show has read the list (the STAR
  register; "Loading the STARs." while it reads).
- **The label in the name** (T366, F4; WCAG 2.5.3): a button's accessible name contains its visible words. My
  authorisations' cards read "Download certificate", named "Download certificate for PAED-001"; No longer in force's
  "Download", named "Download certificate for PAED-002 (revoked)"; while one runs, "Generating…", named "Download
  certificate for PAED-001, generating".
- **The focus ring** (2026-09-27, T335, flow 01; T322, T328): every element a keyboard focuses shows a 2px solid
  `--focus-ring` outline at a 2px offset, from one `:focus-visible` rule for every element. Until T328 the rule was a list
  of classes, so a focusable scroll region (Decisions due's summary, `.table-container[tabindex="0"]`), a tab and a
  checkbox showed the browser's own 1px ring. The ring is 4.86:1 on white and 4.61:1 on the page (T322: the old one was
  2.99:1 there). On dark chrome it is `--nav-focus-ring`, set by that chrome's own stylesheet, since `--focus-ring` is
  2.90:1 on the gradient's start (§ Design tokens). Never remove a focus outline without replacing it: the only rule
  that does is `h1[tabindex="-1"]:focus`, the heading `FocusOnNavigate` focuses for the screen reader, which no keyboard
  reaches. `Design/StylesheetRuleTests` holds both.
- **Reduced motion** (2026-09-27, T335, flow 01; S17). Under `@media (prefers-reduced-motion: reduce)` nothing slides,
  fades or pulses: every transition's duration and delay go to 0, and every animation runs for 0.01ms, once, with no
  delay, so it jumps to its last frame. That `app.css` rule is a general safety, for any animation that has no
  reduced-motion rule of its own. The reconnect dialog has one: the dialog is opaque at rest (only its fade keyframes
  change its opacity), and `ReconnectModal.razor.css` sets `animation: none` and `transition: none` on it, its backdrop,
  the spinner and the bar's fill. So it shows at once and still, the bar's fill standing where the design draws it, and
  its words carry the state. The skeleton is a still `--header-bg` block (§ Skeleton loaders). Every transition in
  `app.css` runs at `--motion-fast` (150ms), which `Design/StylesheetRuleTests` holds.
- **The shell** (2026-09-27, T335, flow 01; § Layout grid, § The NavMenu).
  - **The nav ring:** every focusable control on dark chrome (the sidebar, the phone bar, the open menu's foot, the
    signed-out bar) takes `--nav-focus-ring`, 2px at a 2px offset, set by `MainLayout.razor.css`, `NavMenu.razor.css`
    and `NavItemLink.razor.css` over the page's ring. `Navigation/MainLayoutTests` holds each.
  - **One current item:** at most one nav item is lit, and only it carries `aria-current`: `"page"` on a list, `"true"`
    on the owner of a page under it. On My account the account row's name carries `aria-current="page"`, and the trail's
    last crumb does on a page that has one. `Navigation/ActiveNavItemTests` renders every routable page for every acting
    role.
  - **Target sizes:** a nav row is 28px at a pointer's width and 44px on a phone, 4px apart; the account link 32px, 44px
    on a phone; the switch 32px, 44px on a phone; the Menu toggle, Sign in on a phone, the phone menu's Sign out and the
    folded trail's link 44px.
  - **The scroll list:** only the nav list scrolls, and it takes no tabindex, so it adds no tab stop to every page; the
    browser brings each focused link into view, and the lit item is scrolled into view as the page loads.
  - **The phone toggle** is a real checkbox, visually hidden and focusable, named by its label ("Menu" or "Close"); its
    checked state is what a screen reader hears, so nothing carries `aria-expanded`. Every navigation closes it.
  - **A contrast theme** keeps the current-page cues: the lit item's bar and My account's underline are drawn again as a
    border and a text underline in `CanvasText` (§ Layout grid).
  - **Landmarks:** one `<header>`, the banner, holding the brand, the navigation and the account row (the review of the
    t335 branch: the brand and the account row were outside every landmark); in it one `<nav aria-label="Main">`; one
    `<nav aria-label="Breadcrumb">` for a trail; and the page in `<main>`. A nav group's heading is a `<p>` that names its
    list, so the page's `<h1>` stays its first heading.
- Never leave the focus on the page body. A button is not disabled by its own action, and says it is unavailable with
  `aria-disabled` while that action runs; an action that is done moves the focus to its result, and one whose button is
  gone does too (§ Button system, T234).
- An invalid field is marked by a stripe as well as the danger colour, and stays marked in a contrast theme (WCAG 1.4.1,
  § Form system, T236). Its focus ring is the usual outline, outside the stripe.
- Up/down reorder buttons (T019) are keyboard-focusable `<button type="button">` with `aria-label="Move field up"`.
- **A status line after a focus move** (flow 21, S22): where an action moves the focus to a heading and says what it did
  in place (Move to section's "Moved to ‹section›, at its end.", Repeat's "Wrote 3 sections: …"), the line is a
  `role="status"` paragraph that the focused heading names with `aria-describedby` while it stands, so it is read with
  the heading. Condition rows are named groups (a fieldset each, legend "Condition ‹n›"; Remove numbered). A radio that
  removes work (Always) keeps it until Save draft and says so (S20). The diagram is one image with its own name; the
  tables are its words. No id holds a space or a bracket (workflow keys are refused otherwise).
- **44px below 641px in the builder's new parts** (flow 21): the Shown and Section parts' selects, inputs, buttons and
  radio labels (`.shown-part`, `.section-part`), the stacked workflow tables' buttons, the chips, the credit cards'
  buttons and Repeat's panel are 44px on a phone.
- `<fieldset>` is reset to no border/padding and its `<legend>` styled as a heading — this is the semantic grouping for multi-field clusters. A fieldset that is one field (a group of checkboxes) is a `.form-group`, whose legend reads as a label (§ Form system, T188).

## Icons

- One `Icon.razor` wraps `<svg>` + `<use href="/icons/{name}.svg#i" />` or inline path data.
- The reconnect dialog inlines its Lucide paths instead (`ReconnectModal.razor`): it shows when the server cannot be
  reached, so it cannot fetch an `/icons/` file then (2026-09-27, T335, flow 01; § The reconnect dialog and the error
  bar).
- Icons live under `src/Wombat.Web/wwwroot/icons/` as individual SVG files, copied from Lucide (MIT licensed, compatible with AGPL-3.0).
- The nav uses the same `Icon.razor`, 20px, each item naming its glyph in `Navigation/NavItems.cs`;
  `NavItemLink.razor.css` only spaces it (§ The NavMenu). Every name must be a file under `wwwroot/icons/`, which
  `NavMenuAuthorizationTests` checks.
- **Do not load a Bootstrap Icons font.** ClinicAssist tried and the `<i class="bi bi-*">` approach renders nothing without the font, silently. Repeating that mistake is not on the table.

## Page-level patterns

Every page in `Wombat.Web` follows one of these shapes. Pick one at the top of the file and stick to it.

**A page is named once, in the same words, wherever it is named** (T190; D10 of the flow 01 review; 2026-09-27, T335,
flow 01). Its nav label, its heading, its breadcrumb and its tab are the same words, in sentence case.

- **The tab is "<Stem> · Wombat"** on every routable page: `<PageTitle>Audit log · Wombat</PageTitle>`, the separator
  U+00B7 with a space each side. Until T190 the tabs read "Dashboard — Wombat", "Sign in - Wombat", or the page alone.
- **Sentence case.** The first word is capitalised, and after it only acronyms and proper nouns: EPA, EPAs, MSF, SSO,
  STAR, CPSA, PDF, Mini-CEX, DOPS, CbD, and College where it names the College. "Activity inbox", "Sub-specialities",
  "Create college". A name that comes from data (an activity type's, a person's) is printed as it is stored.
- **The stem is the page's heading**: its `PageHeader` Title, or on an account page the card's `<h2>`. A page the nav
  opens is headed by its nav label: "Log an activity" (`/activities/new`), "MSF reports", "My data rights", "SSO
  mappings", "My account" (`/account/profile`).
- **A heading that changes is one expression, which the title and the header share**: a member
  (`<PageTitle>@Heading · Wombat</PageTitle>` beside `<PageHeader Title="@Heading" …>`) or a choice of two literals
  (`@(IsNew ? "Create EPA" : "Edit EPA")`). Until it has loaded the member says what the page is ("Activity",
  "Activity type"), never nothing. An activity's page is named for its type ("Mini-CEX (Paediatrics) · Wombat").
- **The title rule** (T361, flow 07): a record page's h1 names its subject, "Lerato Molefe · 2026 S2" on a committee
  review (tab "Lerato Molefe · 2026 S2 · Wombat"), and says what the page is, "Committee review", while it loads or when
  its read failed. An MSF campaign's page is "MSF campaign for Lerato Molefe" ("MSF campaign" while it loads), and the
  create page "New MSF campaign" (T369). Its subtitle carries the rest ("Annual progression review · Paed Annual Review Panel · Training year
  4"), and on the committee review, for the four roles flow 06's registrar page admits, "Lerato Molefe's progress" under
  it, a link alone on its line (`.review-progress-link`, `PageHeader`'s `SubtitleContent`).
- **A trainee's profile is "‹name›'s programme"** (2026-10-27, T379, flow 13, T2): h1, tab and crumb
  (`PortfolioWords.ProgrammeOf`), "Trainee profile" while it loads and when its read failed, "Profile unavailable" for an
  id it cannot open. No Back to trainees: the trail returns. Its header's one action is "Export ‹name›'s portfolio" where
  the export would not be refused (`ExportPortfolioAction`, `MayExport`). The summary is a `dl.detail-list` named "Trainee
  summary" (no visible heading, no "Name:" row): Status in one row, Active a plain word, Completed the green badge and the
  day, Inactive the grey badge and "Left the programme: ‹day›" (§ Badges). Training year in the next row, in Current
  trainees' and Admit's words: "Training year 4" today, "Not started: the programme starts on ‹day›" before the start, and
  an ended record's "Training year 4 when it ended" (T306). An ended record shows the outcome first: the
  result at its top when it has just ended, the details read-only under "This programme has ended, …", then The account
  (the person's roles now, or what holding none still allows; only the user page's link when the account is locked;
  nothing for an erased person, whose record is read under the pseudonym).
- **After a refused post the title starts "Error: "** (WCAG technique G88): the change password page, the MSF respondent
  page.

`Hosting/PageTitleTests` reads every routable component's source, found by reflection over `[Route]`, and fails on a
page with no title, a title without the suffix, a stem not in sentence case, or a stem that is not the heading (a
literal is compared with a literal, an expression with the same expression). A page whose heading it cannot read says
why in the test: the specialities redirect has none, and the MSF respondent page's states are held by
`MsfRespondPageHostingTests`. `TestSupport/TabTitle` reads a rendered page's tab in bUnit, which renders no
`HeadOutlet`; a page whose title is computed checks it after its load there, as the builder's tests do (its tab was empty
once the editor had loaded, T190's note).

**A person is shown by name, never by user id** (T142). The name is a field on the page's DTO, filled by the query
that serves the page with one `UserDisplayNames.ResolveAsync` call for every id it lists. Razor never looks a name up,
nothing looks one up per row, and a mapper that other handlers share stays lookup-free. The id is shown only where no
user by that id exists, or the user has no name on record. Plain text, not `<code>`: a name is not an identifier. A
filter that narrows a list to one person takes what the list shows, a name, not an id.

Five pages keep ids on purpose. The audit log and an audit entry (`/admin/audit`), and the data-rights request list and
a request (`/admin/data-rights`), because the id is the record there. The anonymous portfolio verification page
(`/portfolio/verify`), because it must not disclose a name. No input takes a raw user id: the committee review schedule
form's trainee is a picker since T182.

**A workflow state or move is shown by its label, never by its key** (T220). The activity page's header, summary and
history, the activity lists, the dashboards' badges, the committee's evidence snapshot and the portfolio PDF all print
the label the query carried from the activity's pinned workflow (`CurrentStateLabel`, `FromStateLabel`, `ToStateLabel`,
`TransitionLabel`, `FinalStateLabel`, `SourceStateLabel`), so a page names a state as the refusals and notices on it do
(T189): "Awaiting supervisor", not `submitted`. A move is named as its button is, in sentence case ("Sign off", T350).
Razor never works a label out. The key appears only as what picks a badge's colour (`BadgeFor.ActivityState(item.CurrentState, item.IsFinished)`,
§ Badges), and as text only where the pinned workflow cannot name it.

**A committee review's state is shown by its label, never by the enum's name** (T250). The schedule, the review page,
the trainee's own reviews and the portfolio PDF print one label per state, `CommitteeDecisionWording.StateLabel`, which
the review DTOs carry as `StateLabel`: "Scheduled", "In progress", "Decided", "Ratified", "Under appeal" and "Closed".
`Final` reads "Closed", since a review reaches it when a formative review is closed or when an appeal is resolved. A
refusal that names a review's state mid-sentence uses `StateInSentence`, which is built from the same labels ("decided,
not yet ratified"). The data-rights JSON export keeps the stored value, because it is the record.

### Breadcrumbs

(2026-09-27, T335, flow 01; D5; R2-Rules § 3, R2-Detail-*.) `PageHeader` draws the page's trail above its header, from
the owner table (`NavOwners.TrailTo`), so a page gets it by having a header; `Breadcrumbs.razor` renders it.

- **Under an owner:** Home › the owner › the page. The owner is the nav item the page lights for the acting role (§ The
  NavMenu), so the trail follows the owning list, not the page the person came from (D5: an activity opened from a
  committee review is under the inbox for an Assessor; flow 07 decides whether evidence gets a context trail).
- **With no owner for the acting role**, on a page in the owner table or on a list the acting role's menu does not
  offer: Home › the page.
- **None** on Home, on a list the acting role's menu offers (its own "Home › the list" is the trail its pages inherit,
  R2-ErrorBar), on My account and the sign-in pages, and on the failure pages.
- **Change password:** Home › My account › Change password.
- **The page's own crumb** is its title, a `<span aria-current="page">` in body text at weight 600; the others are links,
  separated by a 14px chevron. A header whose crumb is not its title passes `CurrentCrumb`: a data-rights request's is
  its id, from the first render, since the address holds it (2026-10-30, T387, flow 14, N14; until T387 "once it has
  loaded", the review of the t335 branch; `ActiveNavItemTests`), and "Request unavailable" for a null read.
- **A crumb between the owner and the page**, where the owner table names one, is passed by the page as `Trail`: the
  College on a College's specialities, for the Administrator (Home › Colleges › the College › Specialities). For the
  College admin the College is the page's own crumb (Home › Specialities › the College).
- **A page drawn in place of another** names itself: Access denied, drawn at the address of the page that refused (D6),
  passes `Page="typeof(AccessDenied)"`, so its trail is its own (none), not the refused page's.
- **Below 641px** the trail folds to one 44px link to its parent, the crumb before the page's own, led by a back chevron
  (R2-Detail-Phone): `.breadcrumb-ancestor`, `.breadcrumb-current` and the separators are hidden there.
- **Its place:** at the top of the article, whose padding spaces it from the bar, and 16px above the header
  (`.breadcrumbs { margin: 0 0 var(--space-md) }`, R2-Detail-*). Until the review of the t335 branch it stood 16px under
  the bar, and the heading's browser margin kept the header off it.

`Navigation/ActiveNavItemTests` holds the trail.

### List page

```
<PageTitle>… · Wombat</PageTitle>

<PageHeader Title="…" Subtitle="…">
  <Actions>
    <a class="btn btn-primary" href="/…">Create …</a>
  </Actions>
</PageHeader>

<div class="search-container shadow-sm mb-4">
  <div class="search-grid">
    <div class="search-field">…</div>
  </div>
</div>

@if (IsLoading)            { <Skeleton … /> × N }
else if (LoadError is not null) { <Alert Kind="danger" /> }
else if (Items.Count == 0)      { <DetailCard Empty CTA /> }
else
{
  <div class="table-container shadow">
    <table class="clinic-table"> … </table>
  </div>
  <PagerControls … />
}
```

**A list of work opens with Needs you when the reader has any** (2026-09-29, T342, flow 03; R3-C-Mine, E8). My
activities (`/activities/mine`) is headed "My activities", "Everything you have filed or logged, newest encounter first."
(the query's order: the encounter date, newest first), with "Log an activity" as its header action. Then:

- **Needs you**, only when there is any: a `.detail-card` headed by an `h2` "Needs you" whose count is a badge to the eye
  and words to a screen reader (`aria-hidden` on the badge, a `.visually-hidden` ", 2 items"; A16), the rule line
  (`.needs-you-rule`) "Your drafts, and work returned to you. A request you can still cancel is with its assessor, so it
  is not here: it is under All activities.", then the rows. The rows are `NeedsYouList` (`Shared/Activities`), drawn
  from `ListNeedsYouQuery`, the same component and the same read on Home's card: a `.stack-list.needs-you` of
  `.needs-you-row`s carrying `.detail-card--emphasis`'s stripe, each the activity's link, its state's badge and why it is
  there (`.needs-you-why`): "Returned to you by Sarah Botha on 2026-09-29. Change it and submit again." or "Not submitted
  yet. It is in nobody's inbox until you submit it." (a draft is not private, C2: never "nobody can see it"). The words
  are `ActivityListWords`'. **A draft names its author's own move** (`DraftWords`, T348), here, on Log an activity and
  on the activity's page alike: a type whose move finishes it (the teaching log's Log) reads "Not logged yet. Nothing
  happens to it until you log it.", never "submit".
- **All activities (<total>)**: a stacked `DataTable` (below) with the columns Activity, Who has it now, State and
  Credit, a page of 20 at a time under `PagerControls` (`ActivityListPageDto`); a page turn puts the focus on the list's
  heading. Who has it now reads "You", the holder's name, "Nobody named" (a move a role holds; the State column says the
  state, T349), "Done" or "Closed". Credit is `CreditOutcome.Label` ("1 item", "None", "—"). An EPA not in force now is marked
  under the link, "PAED-006 (no longer in use)" (T231).
  - **The Credit cell links to what the credit made** (2026-10-04, T355, flow 05; C7, Q7): where a completion credited
    an item and names its EPA, "1 item" is a link to that EPA's page under My progress (`ProgressLinks.Epa`,
    `/portfolio/progress/{EpaId}`), `a.credit-link`, named "1 item to PAED-001, in My progress"
    (`ProgressLinks.CreditTo`); a 44px block below 641px (§ Dashboard page, the block-link rule). "—" (MSF, which counts
    towards no target) and "None" stay text. Nothing else on the page changes for it.
- **An activity's link** (`ActivityLink`, `.activity-link`) is its name, "Type · EPA · date" (`DisplayName`, E7, E9),
  with a second line (`.activity-link-to`): "to David Naidoo" for work that goes to its nominee, "with Sarah Botha" for
  work discussed or reviewed with them (the type's shape, `ActivityTypeShape.DiscussedOrReviewed`: the reflection, the
  portfolio review). In an assessor's lists (the Activity inbox, the Assessor's Home, the way on; `FromSubject`, T350)
  the second line is "from Anele Dlamini", the registrar the work comes from. No second line when there is no nominee,
  or when the name already ends with them (E7). On the activity's page the name is counted over all the registrar's
  activities, so every reader sees one h1 (T345): its suffix tells a reader of this activity that the registrar holds
  another of the same type, EPA and date, possibly an unfiled draft (C2), and nothing else of it (not its id, state,
  words or nominee). A visually
  hidden ", " stands between the two lines, so the link reads as two phrases; a name two links on the page would still
  share adds an `aria-label` that starts with the link's words and adds its state, then "(1 of 2)"
  (`ActivityRowNames.Links`, T280).
- **Empty**: "No activities yet" · "Log an activity to ask an assessor to rate an encounter, or to log a teaching
  session." with Log an activity. **Loading**: skeletons. **Load error**: `StatePanel`'s alert with Try again, "Could not
  load your activities. Nothing has changed. Try again, or come back in a few minutes.", never the exception's text.

**A list page may hold two headed, counted sections, the second paged** (2026-09-30, T350, flow 04, R2; R3-C-Inbox,
round 1 Q1). The Activity inbox (`/activities/inbox`) is headed "Activity inbox", "What waits for you to rate, review or
discuss.", with no header action. Then:

- **Waiting for you** (`section.list-section`, `h2#waiting-h`, `tabindex="-1"`): its count in words as the heading's
  badge, "2 waiting, 1 overdue" (none when nothing waits), the rule line "Oldest first. Overdue once it has waited 7
  days.", then a stacked `DataTable` of every row of `ListWaitingForYouQuery` (the read Home's card and the activity
  page's way on share, T297) with the columns **Activity, EPA, State, Waiting**. The Activity cell is the link, its name
  "Type · EPA · date" and its second line "from <registrar>" (**`ActivityLink`'s second line reads "from <registrar>" in
  the assessor's lists**, `FromSubject`); the EPA cell (`td.epa-cell`) is "Code — Title", "(no longer in use)" for a
  paused EPA; the State cell is the state's badge with "Overdue" beside it (`.needs-you-badges`); **the Waiting column
  replaces Updated**: "8 days" or "Less than a day" over "since 2026-09-22 08:06 SAST" (`td.waited-cell`, South African
  time with its zone, never the server's). A row waits from its newest move, never a save (`ActivityWaitClock`, T351).
  Only the EPA and Waiting cells carry `data-label`; the link and the badges say what they are. Empty: "Inbox clear" ·
  "Nothing is waiting for you."
- **Decided by you** (`h2#decided-h`, `tabindex="-1"`, the target of Home's "All your decisions"): "45 decisions" as its
  badge, the rule line "Newest first. Everything you completed, declined, discussed or signed off.", a stacked table of
  **Activity, Decision, Decided, Credit** (the decision's badge, its SAST moment, `CreditOutcome.Label`), 20 a page
  under `PagerControls`. A page turn puts the focus on the section's heading; **the pager's Previous and Next are
  `aria-disabled` at its ends, never `disabled`**, so the pressed button keeps its place and its focus, and a press there
  sends nothing (C10 f). Empty: "No decisions yet."
- **Loading**: each section's heading over skeletons, and a status "Loading the Activity inbox." (C11; `LoadingStatus`,
  T352: present from the first render and empty in it, the words after it). **Load error**: `StatePanel`'s alert with
  Try again, "Could not load the Activity inbox. Nothing has changed. Try again, or come back in a few minutes.", never
  the exception's text; Try again's answer puts the focus on "Waiting for you".
- **Two links that would read the same** add their state, then ", waiting since … SAST" (or ", decided … SAST"), then
  "(1 of 2)" to their accessible name, one naming over both sections (`AssessorRowNames`; C11).

**The Activity inbox for a registrar** (T342): its reads leave out the author's own arms, so a caller holding no role
but Trainee (or PendingTrainee) always finds it empty, and its empty state says where their work is: "Nothing here is
yours to act on." · "This inbox holds work that assessors rate, discuss or review. Your drafts and work returned to you
are under My activities, in Needs you." with Open My activities. Unchanged by T350 but for the subtitle. Anyone holding
another role gets the two sections.

**Which MSF tables stack** (T369, S13): the campaign list and their list of reports, both written by hand with both
stack classes, so at 900px and below (build review D2); the count tables on the campaign page and the report never,
since two or three narrow columns fit 358px.

**The stacked table** (`.clinic-table--stack`, `DataTable`'s `Stack`; T342, A8). Below 641px each row is a block of its
cells, one under another. The `thead` stays in the table, visually hidden (never `display: none`), so a screen reader
still has each cell's column; the table, row groups, rows, headers and cells carry explicit roles (`table`, `rowgroup`,
`row`, `columnheader`, `cell`), since a row laid out as a grid loses its table semantics in some browsers. A cell whose
value does not say what it is carries `data-label` (the column's name), shown before the value as
`content: attr(data-label) ": " / ""`: empty alternative text, so the column's name is not read twice. A cell that says
what it is (the link, the state's badge) has none.

**A list's filters are applied with Show** (2026-10-05, T358, flow 06; round 3 item 31, D3, D9; R2-Trainees, R2-Waiting).
A list's filters are a GET form above it: the fields, then Show (primary) and, once any is set, Clear filters. Nothing
changes until Show; the address carries the filters. The list's heading counts the answer ("5 of 5 current registrars
are short on PAED-002") and takes the focus. A filter that leaves nothing is "No &lt;row&gt; matches these filters.",
what was asked, and Clear filters; an empty list draws no form.

- **The form** is a real `<form class="search-container">` named for its list (`aria-label="Filter Programme
  trainees"`), so Enter is Show. Its fields are `.search-field`s in a `.search-grid`, each a labelled control; then
  `div.search-field.filter-actions`: Show (`btn-primary`) and, once any filter is set, Clear filters (`btn-outline`), side
  by side on the fields' bottom line (`.filter-actions`: a row, `align-self: end`, review 25). Below 641px each of its
  buttons is 44px and the row's width. No field acts on change: no live filtering, and nothing on the page moves while a
  field is being set.
- **Show** navigates to the page's own address with the filters as its query (`?short=2&year=4&filed=true`; Waiting for
  assessors `?show=overdue&with=<id>`); the page reads them as query parameters and reads the list again whenever they
  change, so the address, Back and a shared link all show what was asked. **Clear filters** navigates to the bare route.
  The page number is not in the address: Show starts from the first page.
- **The heading counts the answer** in the list's own words, and takes the focus after Show and after a page turn
  (`h2.list-section-title`, `tabindex="-1"`): with no filter, the count ("5 current registrars", "3 waiting, 2
  overdue"); with one, its own sentence ("1 of 5 current registrars has filed nothing in 30 days", "1 waiting, 1 overdue,
  with Mohammed Patel"); with several, "2 of 5 current registrars match these filters", what was asked in the rule line
  (D9). Every count has its singular.
- **No match is not empty.** When the filters leave nothing, the heading is "0 of 5 current registrars" ("0 of 2
  waiting"), and an empty-state card says "No registrar matches these filters." ("No request matches these filters."),
  what was asked ("Overdue only, with Fatima Khumalo."), and Clear filters: one pattern and one button word for every
  list (review 33). When there is nothing to filter, the page draws its empty state and no form.
- The select that picks a kind of row is named for what it filters ("Waiting": All, Overdue only), never "Show", which
  is the button's (review 31).

**Assessors** (`/admin/assessors`, T376, flow 12, lane T; T01–T14) lists every holder of the Assessor role in the
reader's scope, by last name, joined to their training record if one is kept (Q2), in `.people-page`: "Assessors at
‹institution›" with its count, the caption "At ‹institution›, by last name: each holder of the Assessor role, and the
training recorded on their page.", and a `StackWide` table of Name (the row header, the name over the address, no
`.col-wrap`), Scope (`PersonScopeWords`), Training status ("Not recorded" for no record: Not started is a record), Training
completed (`.inv-when`; "—" with no record, "Not recorded" for a record with no date) and one action, "Record training" or
"Edit training" named "… for ‹name›", to the person's page at `?section=training`. The list records nothing itself and has
no create action. The Administrator's adds an Institution column (T14). Nobody holding the role is the card "Nobody holds
the Assessor role yet"; the pager shows only when the holders run past the smallest page size (`PagerControls.Drawn`, F9, T390), its
turn focusing the heading. A removed Assessor is not listed (Q18), with no note saying so (S11).

**Users' filter** (2026-10-23, T376, flow 12, lane U; S6, S21, F9, Q22): the same pattern as a card,
`form.detail-card.people-filter` with `role="search"` and the name "Filter ‹list›" ("Filter people"), its fields on
`.search-grid` (Name or email with the hint "A name in either order, part of one, or an address."; Role: Any role, the
roles in the institution's order with Pending trainee before Trainee, then No role, and Administrator and College admin
first for the Administrator alone; Status: Any status, Active, Locked out), then `.filter-actions`: Show (primary) and
Clear (outline), always shown. Nothing filters per keystroke. Every value is in the address (`?q=`, `role=`, `status=`
`active` or `locked`, `page=`, `size=`; `PeopleLinks`), so Home's role links and a person's way back (`back=`, rebuilt
from its parsed values by `PeopleLinks.SafeUsersReturn`) open the same filtered page; a role not offered to the reader
reads as Any role. The heading ("People") carries the count beside it as `.inv-count`: the number with no filter ("10"),
else "1 of 10 match “zulu”", "2 of 14 hold no role"; a visually hidden status says it as a sentence ("1 of 10 people match
“zulu”.", "No one matches “zzz”."), and the heading takes the focus after Show, Clear and a page turn. No match is the
empty card "No one matches “zzz”" over "Nobody at ‹institution› has “zzz” in their name or address. Press Clear to see all
10 people." **The pager is drawn only when the matches run past the smallest page size** (`PagerControls.Drawn(MatchCount)`;
round-3-check Left 2, amended by T390), so a list of ten has none, and one of fifteen keeps it at 20 a page.

**Scheduled jobs** (`/admin/jobs`, 2026-11-11, T400, flow 18, lane B; R3-J01–J10, R2-J11, J12; the fix pass, S4):
`.people-page.jobs-page` under the subtitle "The eight jobs Wombat runs on a schedule. Run one now, disable or enable one,
or read every run in Run history.", Run history the header action (it needs no data). The one result region
(`ActionResult`) stands **above the list** (Run now's unavailable rule above). The table is `StackWide` in the 1150px stack
(C1), captioned "Scheduled jobs", no pager: Job the row header, the key over its description in `.person-cell` (S7);
Schedule in words in South African time (`ScheduleWords`: "Daily at 09:00 SAST", "Hourly, on the hour", "Tuesdays at
01:00 SAST", a UTC hour of 22 or 23 moving the day) over its cron as the scheduler reads it, "cron 0 7 * * *, UTC", any
other cron that line alone; Last run the South African day and the hour (`ClockToMinute`, "21:39 SAST"), one `.nowrap`,
its status badge under it (Running, Succeeded, Failed, never an enum's name read through; "Unknown" otherwise) and a
failed run's first error line under that, or "Not run yet" muted; Next run by the host's own rule (`JobSchedule`, K5):
"None while disabled" muted, "None: the schedule cannot be read" muted for a cron that does not parse, "At the next check,
within 30 seconds" for a job already due, else the day and the hour as Last run's. The actions cell holds Run now (named
"Run now: ‹key›") and Disable or Enable (named "Disable ‹key›", "Enable ‹key›"), outline and small, and "Enable it to run
it." beside them on a disabled job.

**Run history** (`/admin/jobs/runs`, 2026-11-11, T400, flow 18, lane B; R3-R01–R09, R2-R03, R08, R10, R11; the fix pass,
S4): `.people-page.job-runs-page` under "Every run of the eight jobs, newest first, kept for 90 days.", no Back (the
trail). Its filter is the audit log's form (`form.search-container.people-filter`, `role="search"`, "Filter the runs"):
Job a select of the stored jobs' keys with "All jobs" first, so it cannot miss (a key the address names but no job
stores is added, shown selected; each option is `@key`ed by its job, so the option the address chose before the first
read is the same element after it and stays selected: unkeyed, the diff rewrote its value to activity-draft-nudge, T400's
replay); Status (All, Running, Succeeded, Failed); From and To as South African days (`type="date"`,
labelled "From (a South African day)", "To (a South African day)": a day runs from its 00:00 SAST, 22:00 UTC the day
before, K7); then `.filter-actions`: Show, `aria-disabled` until the first read is in, and Clear filters only while a
filter is applied. **Nothing filters until Show**, and Show writes the page's own address, which is the page's state:
`?job=&status=&from=&to=&page=`, with `size=` only where the page size is not 50 (`RunHistoryAddress`), so Home's and a
failed run's "Its runs" (`JobLinks.RunsOf(key, "Failed")`) and the way back open the same rows; the page reads its address
whenever it changes, and a value it cannot read (a status that is none of the three, a day not `yyyy-MM-dd`, a page below
1, a size the pager does not offer) is left out. Under the filter, always drawn, is `h2.list-section-title` "Runs"
(`tabindex="-1"`), then **the count line** (`p[tabindex=-1]`, "21 runs.", "1 run.", "2,800 runs.", "No runs match these
filters."), no live region, which takes the focus after Show; a page turn focuses "Runs", Clear filters and "Clear the
filters" focus Job, a change of page size leaves the focus on its select. The table is `StackWide` in the 1024px stack
(C1), captioned "Runs, newest first": Job the row header (the key alone, unbroken from 1151px), Started (the day and
the hour to the second, one `.nowrap`), Duration (`.col-fit--wide`: "7 ms", "1.2 s", "2 min 5 s", "—" while it runs), Status (the badge, a
failed run's error whole under it, T1) and Ran by (the person's name now, an erased person's pseudonym, or "Scheduler").
`PagerControls` follows at 50 a page in its own order; a page past the last (a hand-made address) reads the last. No match
is the card "No runs match" / "The filters are kept above. Clear them to see all 21." with "Clear the filters"; no run
held at all is "No job has run yet" / "The scheduler runs each job at its time; Scheduled jobs shows when each runs
next." with no count line and no pager, and Show then focuses "Runs". A failed read is the house sentence with Try again,
which focuses the h1 once it reads.

**The audit log** (`/admin/audit`, 2026-11-11, T400, flow 18, lane C; R3-L01–L13, R2-L14, L15): `.people-page.audit-page`,
headed "Audit log" under the subtitle by role ("Every consequential action at ‹institution›, newest first." / "… across
the institutions, and those with no institution, newest first."), no header action. Its filter is Users' card pattern
without the card (`form.search-container.people-filter`, `role="search"`, "Filter the audit log"): Category by label
(`AuditWords`, never the enum's name), Action (part of a name, with its hint), Person's user id, Subject type, From (SAST)
and To (SAST) as `datetime-local` on the South African clock (To's hint "Empty: up to when you press Show."), Result, and
Institution for the Administrator alone (All institutions, No institution, then each by name); then `.filter-actions`:
Show and, once a filter is applied, Clear filters. Show is `aria-disabled` until the first read is in. **The window is
fixed and said** (T21, T277): on arrival the last 24 hours to the moment the page opened, after Show from From to To or
to the moment Show was pressed; the moment rides in the address (`opened=` or `shown=`, beside `category=`, `action=`,
`person=`, `subject=`, `from=`, `to=`, `result=`, `institution=`, `page=`, `size=`; `AuditLinks`, `AuditLogAddress`), so
a page turn and the trail back from an entry read between the same two moments. Under `h2.list-section-title` "Actions"
come **the count line** (`p[tabindex=-1]`, "166 actions.", "1 action.", "No actions match these filters."), which takes
the focus after Show and **is no live region**, and the window line (`p.muted.text-sm`, "Read from 2026-11-10 18:58 SAST
to 20:24 SAST, when you pressed Show. Turning a page keeps this window."), a standing notice. The table is `StackWide`
in the 1150px stack (C1) with the caption "Actions, newest first": When (the day and the hour each `.nowrap`, so a time
breaks only between them), Person (the name read now, an erased person's pseudonym; "MSF respondent (no account)", "No
signed-in person"; for the Administrator `.person-cell` with the institution under it, "No institution" for none), Category,
Action (`.col-wrap`), Result (the badge, a failure's stored words under it) and Detail (`.col-fit--wide`, its header
visually hidden), named "Detail: ‹action› at ‹YYYY-MM-DD hh:mm:ss› SAST" and made distinct by `RowNames`; no row header.
`PagerControls` is drawn whenever a row is, 50 a page; a page turn focuses "Actions", Clear filters and "Clear the
filters" focus Category, and arriving back by an entry's trail (`entry=`) focuses that entry's Detail. Nothing matching is
the card "No actions match" / "Nothing matches these filters between these times. Widen From and To, or clear the
filters." with "Clear the filters" while a filter is applied (K16).

**Curricula's "An institution's curricula"** (2026-11-02, T392, flow 15, Q18, P4; build review P8, P9): the
Administrator's section under All curricula. Institution (a real `label`, its first option "— Select an institution —") and
Show (outline) sit on `form.search-container`'s `.search-grid`; the choice is the page's state, not the address, and is kept
across an adoption. Show with no institution chosen reads nothing and leaves what is shown: "Choose an institution." under
the select (`div.validation-message role="alert"`, the select `aria-invalid` and described by it), focused. Until Show has
read, the hint "Choose an institution, then Show, to see what it trains against and adopt for it." stands in the section.
Show's answer is the institution's two sections as `h3`s named for it ("Curricula ‹institution› trains against", "Open to
‹institution›"), the first taking the focus. A failed Show is the S7 form in the section: `alert-row` with "Could not load
the curricula. Nothing has changed. Try again, or come back in a few minutes." and Try again, which reads the chosen
institution again; the failure takes the focus. An adoption made whose list cannot be read again keeps its result and adds
"The list could not be read again: reload the page to see it." (P1); the adopt carries the version the dialog named as
superseded, and a stale one is refused in the open section, "Another adoption was made since this page was read, so nothing
was adopted. The list below has been read again." (C4).

**Activity types** (`/admin/activity-types`, 2026-11-10, T398, flow 17, lane B; Q7, Q11, Q12, T326; the fix pass, S4) in
`.people-page.activity-types-page`. The subtitle is by role, never by count: "The forms registrars file and assessors
complete." and then an institution's "You can change the types you set; the College sets its instruments.", a College's
"You can change the types ‹College› sets; the others you can read." (N12: "‹College› has no speciality yet, so there are
no types for you to change."), or the Administrator's "You can change every type but the two that Wombat's releases
write." New activity type is the header action only where the caller may create one.
- **The search** is a `search-grid` with "Search by name or key" and Show, Clear once a search is applied. It is applied
  on Show, to name and key, case-insensitive, on the rows already read: no round trip and no live filtering. The count
  line `p[role="status"][tabindex="-1"]` above the table ("23 activity types.", "12 of 22 activity types match “cpsa”.",
  each with its singular) takes the focus after Show; Clear and "Clear the search" give it to the search input.
- **No match is not empty.** No match is the card 'No activity types match "zzz".' / "The search is kept above. Clear it
  to see all 23." with "Clear the search", the card taking the focus; the empty catalogue is "No activity types" with
  "Create the first activity type to start the builder." for a creator, "No activity type is open to you yet." otherwise.
- **The rows**: the caller's own (those they may write, or whose words they may change, T407) first, then the rest, each part by name (ordinal, ignoring
  case); the Administrator's by name alone. A `DataTable StackWide` captioned "Activity types you can read or change",
  the row header the name over its key in `.person-cell` (a system-managed type's release line, "Written by the MSF
  release.", between them), then Set by (the College by its short code, the institution by name, "The platform", over
  the scope in words), Published ("Version 1" or "Not published"), Draft ("Saved ‹day›" or "None"), Status, and one
  action, Edit where the caller may write the type or, on a system-managed one, change its words (T407), else View, named for its row, in
  a `col-actions col-actions--single` column as wide as its one button. No pager; it stacks from 1150px down (1024px until the replay, `277e4a78`).
- **Loading** is the header, "Loading the activity types." and skeletons; a **load error** `StatePanel`'s alert with
  Try again, "Could not load the activity types. Nothing has changed. Try again, or come back in a few minutes.", never
  the exception's text.

**The EPA list's pager** (2026-11-02, T392, flow 15, P5): `PagerControls` under the table, named "Pages of EPAs", its size
select "EPAs per page", drawn while the list runs past the chosen size (`list.Epas.Count > _pageSize`; T390 holds the
case where a size that holds every row hides the pager). A page turn focuses the h1. The rows are read once and paged on
the page, so a turn reads nothing.

### Detail page

```
<PageHeader Title="@item.Title">
  <Actions>
    <a class="btn btn-outline btn-sm" href="…">Edit</a>
    <button class="btn btn-outline btn-sm" @onclick="…">Delete…</button>   <!-- an outline trigger; the filled danger button is the ConfirmDialog's (§ Button system) -->
  </Actions>
</PageHeader>

<div class="details-grid">                        <!-- 1fr 2fr @ >= 900px, 1fr @ narrow -->
  <aside class="detail-card"> summary </aside>
  <section class="detail-card"> main body </section>
</div>
```

**An audit entry** (`/admin/audit/{id}`, 2026-11-11, T400, flow 18, lane C; R3-E02–E09, R2-E01–E11): a `.user-page` of
`section.detail-card.user-section`s, each named by its `h2`: What happened (When to the millisecond in SAST with "Stored
as ‹…› UTC" under it, Category by label, Action, Institution by name or "No institution", Result with a failure's stored
words), Who (Name: the name read now, "No person: an MSF respondent answers by link, with no account.", or "No signed-in
person"; User id, "None" for none; Address with "Cut to its first 48 bits when stored." or "… 24 bits …" by its prefix),
What it was done to (Type, Id, and the institution and speciality by name, or "No subject"), and Payload, the
Administrator's alone (the query withholds it from anyone else). The payload is laid out one property a line, two spaces
an indent, in its stored key order (parsed and written again, never compared as text), in
`pre.code-block.code-block--region` (`tabindex="0"`, `role="region"`, `aria-labelledby` its h2): its own focusable region
with a ceiling of 28rem of content (`max-height: 28rem` on a `content-box`, so the box is 30rem with its padding and
border) and its own scroll, **named once**, by the h2, so its section carries no name (S4). The subtitle is
"‹action› by ‹person›, ‹YYYY-MM-DD hh:mm:ss› SAST · ‹result›". No Back to log: the trail's Audit log returns to the rows
it was opened from (`back=`, rebuilt by `AuditLinks.SafeLogReturn`).

**A curriculum item's record** (2026-11-02, T392, flow 15, P2): an item the caller reads and may not change (a national
item read by an Institutional admin) opens at its own address as its record, not a form: one `section.detail-card` holding
a `dl.detail-list` with EPA (its label, "(inactive: not in force)" muted when its EPA is paused), Target and decision, Minimum level (the
rung, the scale's name muted under it), Minimum by training year ("Year ‹n›: ‹rung›" a line, or "No year has its own
minimum."), Weight ("—" when none) and Tools (no Completion window since T139); the subtitle "A national item on ‹version›.
The College sets it, so it is read only here."; no Save. Its one action is "Back to Items of ‹curriculum (version)›", an
outline link carrying `?back=‹item›`, so the list focuses that row's View. The list's View is the row action that reaches
it (§ Button system's row actions).

A details grid's lone card keeps the grid's first column. Until T369 a page could opt into giving it the whole row,
`.details-grid--lone-spans` (T266), for the MSF campaign page, whose Quick template card was only on the create page and
whose campaign card sat 223px wide at 1000px with its invitees table scrolling inside it. T369 made that page a column of
cards (`.msf-page`), no page asked any more, and the modifier was deleted (build review D8). Do not stretch a lone card on
every grid: on a grid of like cards one card should look like each of several (My authorisations' STARs, a `.star-grid`
since T366). (The rule that a lone trajectory chart scales with its card is withdrawn: since T355 the chart
is drawn at two fixed sizes and never scaled, § Entrustment standing, and the trajectory.)

**The user page has no details-grid** (T376, flow 12, Q1; `UserDetail.razor`): one column (`.user-page`, 60rem) of
sections. The who line first, a `dl.detail-list` named "Account" (Email with a break after its @, Institution or "Global
(no institution)", Status Active or the Locked out badge, Scope in `PersonScopeWords`' words), then `section.detail-card.user-section`s,
each an h2: Roles and scope (`.role-rows`: each role's label in `WombatRoleLabels.InOrder`'s order, then after a gap its
Remove… or why none, `.role-row-note`; Add a role… opening its note panel), Assessor training (shown whenever the person
holds Assessor; `?section=training` opens it), and Sign-in and access, whose parts are h3 `.section-part`s: Password,
Institutional sign-in and Lockout. Every action's result shows in the part that acted, through `ActionResult`, focused,
one on the page at a time; its first sentence bold. **A person with no role** (S2): an ended programme says how and when
it ended and what is still open ("Pieter du Plessis holds no role: they left the programme on 2026-10-18. They can still
sign in to read their training record (My progress) and their data rights."); no profile says "‹name› holds no role. They
can sign in to My account and My data rights." (`.no-role`). The Lockout part lists only the effects that apply to the
person (the panel line for a Committee member, the trainee line for a Trainee, the assessor line for an Assessor, the
reminders line always, Q17). On the caller's own account the page offers no role, password or lockout change, and its
own institutional sign-in is flow 02's My account. Not found, the h1 is "User" with "User unavailable" and "Go to Users"
(the header's "Back to users" is gone). No pronoun is stored, so the page says "they".

**A curriculum's page has no details-grid** (T394, flow 16, Q4; `CurriculumEdit.razor`): one column (`.user-page.curriculum-page`)
of h2 sections, titled by the version ("Paediatric EPA Curriculum (11.1)"), its subtitle "‹College› · ‹speciality› /
‹sub-speciality› · effective ‹day›", its header's one link "Items (‹n›)" counting the College's national items, and no Back
links. One form card holds Details (the required line, the sub-speciality, then Name and Version, then Effective from and to;
the sub-speciality a `dl.detail-list.curriculum-read-out` with its help once the version holds an item or has been adopted,
Q19) and Open for adoption (the lone box, its help, then the version's reach as a standing `p.muted`, Q2), then Cancel,
Hold back… (on a version stored open) and Save. A new version is its own card: its intro by the national items, New
version, Effective from and to, Clone. Opening asks nothing; Hold back… and a Save with the box unticked on a version
stored open ask one question naming who has adopted it. A create arrives by `?created`, a clone by `?cloned=‹from›`, each
writing its result once, focused (Q5); a save's result says what the box now means (T7). Unknown or out of scope:
"Curriculum unavailable" and "Go to Curricula".

**The College's tree** (2026-11-05, T394, flow 16, Q1; `SpecialitiesList.razor`, `.people-page.college-tree-page`): one page
for the College's specialities and their sub-specialities, Create speciality its header action (drawn only once the tree
is read). Each speciality is a `section.user-section`, its h2 the speciality's name with Edit and Create sub-speciality
beside it in `.form-section-head` (named "Edit the speciality ‹name›", "Create sub-speciality of ‹name›"), its line
(the description if any, then the status word, `CollegeTreeWords.SpecialityLine`) a `p.muted`, then its sub-specialities as a `StackWide` table captioned
by the speciality: Sub-speciality (the row header; a name its speciality shares reads "‹name› (‹speciality›)", N4),
Description only when a row has one, Default scale, Status, and Edit. A speciality with none says so in a `p.muted`. A
save or create returns here by token, writing its result once in the page's one region, focused (S13). The old
Sub-specialities address sends to the section (`CatalogueLinks.CollegeTreeAt`).

**A College's, a speciality's and a sub-speciality's record** (T394, flow 16, D56, R3-B07, A09–A16; amended by T401):
each is a `.user-page` form (`.college-page` one column of full-width fields, 48rem; `.speciality-page`,
`.sub-speciality-page`), the required line first, no Back link, then Cancel and Save, which never asks and never changes
the state. **The state is not a field** (T401, flow 18's Q5, as the institution's record): under the form, a record (never
a create) has a Status section of its own (`section.user-section`, `h2` "Status"), the state's badge (`badge-completed`
Active, the inactive one otherwise) and its sentence in one `p` (what the state means: a new invitation can, or cannot,
name it, and what carries on regardless), then the one trigger the stored state allows in `.actions-cell`: Deactivate… on
a record stored active, Reactivate… on one stored inactive, each an outline button with `aria-haspopup="dialog"` opening
`ConfirmDialog`'s action mode (no count, Q15) and sending its own command (`Deactivate‹Kind›Command`,
`Reactivate‹Kind›Command`). Either stays on the record with its result, focused once the dialog has closed; the fields keep
what was typed and not yet saved. Until T401 the three records had an Active box saved with the form, and Save with it
unticked asked the deactivation's question; the EPA's page (flow 15) keeps that box.

**A scale's page while the scale is in use** (T394, flow 16, Q16, T395, Q18; `.scale-page`): Up, Down and Remove are not
offered, and a `p.field-help.scale-in-use-line` under the levels says "Rungs can be reordered or removed only while nothing
uses this scale." Adding a rung at the top and relabelling one stay allowed. A save refused for a removed rung is one
alert in the page's result region, in Q18's order: the items that need it (Q6, three named then "and ‹n› more."), then
an ended programme's record (T312), then a decision on it, then Q16. Q6's alert offers "Put rung “‹label›” back"
(`.scale-put-back`, S14), which restores the rung where it was; the others offer nothing to put back, and Q16's reads the
page again. The delete's refusal on the list (`.scales-refusal-links`) links the sub-specialities whose default the scale
is (S6). The College admin and the Institutional admin read the list only (D57): no Create, no actions column.

**The reach lines** (T394, flow 16, Q2, Q21's EV2, S16, T8; `CatalogueReachWords`): where the caller may change a national
record, the page says how far a change reaches, by counts and institution names, never a registrar's name, every count
with its singular and its none. A curriculum version's page carries it as a standing `p.muted` under Open for adoption
("Adopted by 1 institution, Kgosi Kgari Teaching Hospital; 3 registrars in training on it.", then "Still used by …" for a
superseder with registrars left, or "No institution has adopted this version yet."); the College's items notice bolds it
with the Alert's own `<strong>` (R3-F05); a national item's subtitle ends with it. **EV2**: a national EPA's page carries
its reach as an info `Alert Role=""` under the result region, standing content and no live region ("PAED-012 is on 1
curriculum adopted by 1 institution, …; 3 registrars in training are measured against it. Its code, title and description
are read at once wherever it is named."), and the same reach is the first paragraph of its pause dialog (R3-E07). None is
shown on an institution's own EPA (P3), on a create, or to a reader. Hold back… names the adopters and says that holding a
version back changes nothing for them.

**Q19's read-out** (T394, flow 16; `.curriculum-read-out`): once a curriculum version holds an item or an institution has
adopted it, its sub-speciality is a `dl.detail-list` read-out ("Paediatrics / Paediatrics") with its help, not a select.
A save that races that change is refused in the page's result region by its cause ("Not saved. This version now holds
items, so its sub-speciality can no longer change. The page has been read again.", or the adopters named), and the
read-out is drawn again.

**The committee review has no details-grid** (T361, flow 07): one column (`.review-page`, a flex column), the sitting bar
under the header, then "Before the committee decides" (when it has something to say), the agenda, the decision (above
the agenda once recorded), "Entrustment against Annexure A", "Multi-source feedback by EPA", the evidence snapshot, the
rating trajectories and the appeals, each section an h2. While the review is under appeal every reader's bar carries "Go
to the appeal" (T366, flow 09, F5): an outline small button (`#sitting-go-to-appeal`) at the bar's right end from 641px,
under the state line at full width and 44px below, moving the focus through `PageFocus` to the Appeals h2
(`tabindex="-1"`), never an `href="#appeals"`, which `<base href="/">` makes a navigation to Home. A formative review shows the bar, the snapshot, the standing,
the MSF coverage and the trajectories. Its loading state is the header "Committee review", "Loading the review…" and a
skeleton with no action; its load error one fixed sentence, "The review could not be loaded. Nothing on it has
changed.", with Try again (T329); an id out of the reader's reach is flow 01's Page not found with "The committee review
could not be found among the reviews you can view." and "Back to Committee reviews".

**Decision panels and a decision panel's page** (2026-10-13, T364, flow 08: boards R2-1, R2-2; Q5, Q6, Q8; C10–C13;
round 3 M6–M8, F2, F5). Both draw inside `div.committee-calendar`, whose phone rules (44px controls below 641px) are
theirs alone.

- **Decision panels** (`/committee/panels`), a list the menu offers: "The panels that take entrustment and progression
  decisions at Kgosi Kgari Teaching Hospital.", New panel in the header once the read is in and creating would be
  accepted. The list is a stacked table at 900px and below (`.clinic-table--stack-wide`), captioned "Decision panels at
  Kgosi Kgari Teaching Hospital": Name (the row header), Scope in words ("Speciality · Paediatrics", "Whole institution",
  never the enum), Members (the count, then who sits by name as
  stored: "4: Thandi Zulu (chair), David Naidoo, Sarah Botha, John van Rensburg (external)"), and Edit, named for its
  panel, where the form would open. An Administrator belongs to no institution, so chooses one first, in a GET form with
  Show (F2: `?institution=`): until then the empty card says "Choose an institution" · "An administrator belongs to no
  institution, so the panels are shown for the one chosen above.". The page names no routing: every panel decides every
  EPA for the trainees it covers, the neonatal EPAs 4 and 5 included (T431, the College's answer to Q13). While the page
  reads: the header, a status line "Loading Decision panels." and skeletons, never a sentence about what it has not read
  (T329). A failed read is "Could not load Decision panels. Nothing has changed. Try again, or come back in a few
  minutes." with Try again (T338).
- **A decision panel's page** (`/committee/panels/{id}`) is titled by the panel: the h1, the tab and the crumb are its
  name, the subtitle what it covers ("Speciality panel · Paediatrics · Kgosi Kgari Teaching Hospital"), and there is no
  "Back to panels" (the trail is the way back, Q6). Two sections, each an h2: **About this panel** (a `.detail-card`
  with a `details-list`: Scope "Speciality: Paediatrics", Institution, Open reviews "None" or "Review #1 (2026 S2,
  scheduled) and 4 more", the first a link where the reader may open it; then "Its name, scope, institution and
  speciality cannot change once it is created. Its members can, even while its reviews are open."), **Who sits on it**
  (the seat picker and Save panel). A new panel lands on its page with "Paed Annual Review Panel was created. Its
  reviews can now be scheduled on Committee reviews." (`?created=1`), and every save's result takes the focus. While it
  reads the h1 is "Decision panel" with "Loading the panel."; a failed read is "Could not load this panel. Nothing has
  changed. …" with Try again; an id out of the reader's reach, or unknown, is flow 01's Page not found, word for word
  (M7). **New panel** (`/committee/panels/new`) is one form (`.form-container`): the h1 "New panel", the subtitle "A
  panel takes entrustment and progression decisions for the trainees it covers. Its name, scope, institution and
  speciality cannot change once it is created.", About this panel (Panel name, Scope, Institution or Speciality, Decides
  for for an institutional administrator), Who sits on it, then Cancel and Create panel. The Coordinator is refused both
  pages (Access denied, unchanged).

**Assessor training** (T376, flow 12, lane T; T03–T07, Q2, Q18, S10) is the user page's section for a holder of
Assessor (`AssessorTrainingSection`, `section.detail-card.user-section`, h2 "Assessor training"), between Roles and scope
and Sign-in and access. With no record it offers "Record training"; with one, the record read out (a `.detail-list` of
Training status, Training completed, Qualifications, each `dd.readonly-value`) and "Edit training", each named "… for
‹name›". Either opens the note panel holding the training form (§ Form system); it asks no institution or speciality,
since an assessor's discipline is the person's one scope (M1). Saved, the result is said in the section and focused: "**Training
saved for Fatima Khumalo:** Provisional (awaiting sign-off), completed 2026-09-20." ("… Trained, no date." for a finished
status with none). `?section=training` (`PeopleLinks.UserTraining`) opens the panel with its first radio focused; for a
person who does not hold Assessor it says once, in the section's place and focused, "‹name› does not hold the Assessor
role, so has no assessor training here." A removed Assessor's record is kept and the section hidden, shown again with the
role. On the caller's own page the record is read out with "You cannot record your own assessor training. Another
administrator can." and no trigger. The old `/admin/assessors/edit?id=‹profile id›` follows the profile to its person's
page at `?section=training`, replacing itself in the history; an unknown, out-of-scope, missing or malformed id is the
user page's "User unavailable" with Go to Users, under Users (Home › Users › User).

### Record page under a personal link

> **Added 2026-10-04, T355, flow 05** (R2, R5; R3-C-Epa): one EPA's page, `/portfolio/progress/{EpaId:int}`
> (`Pages/Portfolio/EpaProgress.razor`). CSS in `app.css`'s Progress section, `/* Flow 05: … (T355) */`, part 5.

- **Owned by My progress for every role, and for a graduate who holds none.** My progress is a personal link, offered to
  whoever holds the Trainee role or a trainee record whatever the acting role, so a page under it is owned whatever the
  acting role, none included: one rule in `NavOwners.OwnerFor` (`NavOwners.IsPersonal`; E3), not one entry per role,
  which would still miss the graduate. It lights My progress with `aria-current="true"`; the trail is Home › My progress ›
  the code. `ActiveNavItemTests` holds the page's policy, `TraineeOrFormerTrainee`, to the link's offer.
- **My authorisations and My activities are under My progress too** (T379, flow 13, Q3, S18; R3-R07, R3-R08), declared
  `UnderAPersonalLink`, for a former trainee: Home › My progress › My authorisations, Home › My progress › My activities,
  My progress lit. My authorisations' policy is `TraineeOrFormerTrainee` (the one role check flow 13 adds); a Trainee
  reads it under My progress as before. My activities is the Trainee's own menu item, so for them it lights itself
  (`Lit` reads the menu first) and draws no trail; it admits any signed-in user (its bare `[Authorize]`), and lights
  nothing for one offered neither link. An activity opened from it by a former trainee is under no item of theirs: its
  trail is Home › the activity (N2).
- **What the record's pages say to a former trainee** (flow 13, lane R). My progress: the built subtitle (S7), then, for a
  reader who holds no Trainee role, the "Your record:" line (`div.record-line`: `p.record-line-label`, then a `ul` labelled
  by it of My authorisations, only where a STAR was ever issued, F6, and My activities), drawn by `MyProgress.razor`
  through `EndedRecord`'s `AfterNotice` fragment, so it stands under the ended notice and before Curriculum targets, as
  R3-R01, R3-R02 and R3-R10 draw it; the registrar page passes none, so it never has the line and its markup is unchanged;
  if the STAR read fails, My activities alone (S8). My authorisations: for a reader with no Trainee role and no STAR, the empty
  card's title is "No STAR was issued to you, so there is no certificate to download." in place of "No active
  authorisations yet", which promises one; that is Spec 3's Empty row (R3-R09 draws the built words, Pieter du Plessis's
  card as a Trainee would read it). The title says it all, so the card has no copy line (`StatePanel` draws no
  `.state-panel-copy` for an empty body). A Trainee keeps the built card. My activities: the built subtitle and,
  where the caller's own programme has ended and they may not file, "Read-only: your programme ended on 2026-10-24, so
  nothing new can be filed."; the table's caption "Every activity filed by you or about you, with who has it now and its
  credit." (for everyone, S18); and under a row whose encounter date is after the last day (never an undated row, T382),
  flow 03's note row (`tr.has-note`, then
  `td.history-note` across the row) "Observed after your last day in the programme, 2026-10-24, so it counts towards
  nothing." (`ActivitySummaryDto.ObservedAfterEnd`, `ActivityListPageDto.SubjectEndedOn`, read on the caller's own list
  only).
- **Addressed by the EPA's id, never its code** (a code is unique only in its namespace). An id that is no item of the
  caller's own curriculum, another institution's or an unknown one, is flow 01's "Page not found", word for word, drawn in
  place with `Page="typeof(NotFound)"`, so it has no trail.
- **Named once.** The h1 is "<code> — <title>", with "(no longer in use)" after it in `span.paused-mark` for a paused EPA
  (`PageHeader.TitleContent`); the tab is the h1's words, mark included ("PAED-012 — Communicating with and counselling
  patients, caregivers and healthcare teams (no longer in use) · Wombat"); the crumb stays the code.
- **One mark each** (T357). An institution's own EPA is text, never a badge (§ Badges: badges are for states): "Kgosi
  Kgari Teaching Hospital's own EPA" (`ProgressWords.LocalMark`, the EPA list's words for a named owner, since an
  Administrator may read the page), first in the subtitle under the h1, and `.muted .text-sm` under the EPA's name in
  My progress's index. A paused EPA is `span.paused-mark` everywhere, through `EpaLabel`: after a name, and under an
  activity's link (My activities, Activities on this EPA) as the code and its mark in `span.activity-cell-epa`.
- **Focus.** The h1 takes the focus on arrival (FocusOnNavigate): no script, no `?epa=` query, no scroll script. One
  header stands above every state, so while the page loads its h1 reads "Loading this EPA" (crumb "Loading…", the always
  present status "Loading this EPA.") and once loaded the same h1, now the EPA's, still has it. Try again answers into the
  h1 (`PageFocus.FocusHeadingAsync`). No new focus rule beyond that: "File it again" lands on Log an activity's h1, the
  crumb back on My progress's h1 (flow 01; note 7).
- **Its parts.** A reversed details grid (`.details-grid--reverse`, 2fr 1fr, one column at 900px and below): Observations
  (`#obs-h`: the figure, its bar and its line, the lines under it, the level line, MSF's `CardLine` whole) and Entrustment
  (`#ent-h`: the STAR from the standing, by EPA id, with its issue, expiry and exit level, or "No STAR yet."); then the
  trajectory (h2 "Rating trajectory") and Activities on this EPA (`#acts-h`, a stacked table of 44px
  `.activity-block-link`s, or "No activity on this EPA yet." with Log an activity). A paused EPA has N6's info Alert under
  the h1, no count and no MSF line, and its Entrustment says it is not in the standing.
- **"Open My authorisations"** (`.epa-auth-link`, a 44px block below 641px) shows where the page has a STAR to show, to
  whomever the page admits: since T379 (flow 13, Q2, Q3; R3-R03, R3-R06) My authorisations is `TraineeOrFormerTrainee`
  as this page is, so a graduate is offered it as a Trainee is. Until then it was `Roles = "Trainee"` and a graduate read
  the STAR here alone (E4). With no STAR, "No STAR yet." and no link (R3-R04).
- **Every read is the caller's own**, and any that fails is the page's load error in fixed words ("Could not load this
  EPA. …"), the h1 and crumb "EPA", the failure logged, never its text (T329, T272).
- **Once the programme has ended (R5)**, the page shows that EPA's periods the same way My progress does, every one
  read-only, with no figure, no bar and no "n more by" line; the chart is the academic year the programme ended in.

### Record page with a workflow

> **Added 2026-09-29, T342, flow 03** (R3-C-Activity, R3-Spec § 2 and § 4): the activity page, `/activities/{id}`. CSS
> under `/* Flow 03: the activity page (T342) */` in `app.css`; the page's parts are `ActivityStatus`, `ActivityAbout`,
> `ActivityForm` (§ Form system), `ActivityWorkflowActions` and `ActivityHistory` (Components/Shared/Activities), and
> their words are `ActivityPageModel`'s.

```
<PageHeader Title="Mini-CEX (Paediatrics) · PAED-002 · 2026-09-09"      <!-- h1, tab and last crumb (E2, E7) -->
            Subtitle="Sipho Ndlovu's request to Fatima Khumalo" />     <!-- its people; no "State:" line -->
<ActionResult Id="activity-result" />                                  <!-- the result -->
<WayOn />                                                              <!-- after another's move: the next row (T350) -->
<RefusalSummary />                                                     <!-- a refusal that names fields (§ Alerts) -->
<section class="detail-card activity-status …">                        <!-- "Who has it now" -->
<div class="details-grid activity-grid">
  <ActivityAbout />                                                    <!-- .details-list -->
  <div class="activity-sections"> the form's sections · SubmitCheck · the action bar · the note panel </div>
  <ActivityAbout Class="only-narrow" IdSuffix="-narrow" />             <!-- a filler's phone only (T350) -->
</div>
<ActivityHistory />                                                    <!-- the table; <details> below 641px -->
```

- **The status card** (`.activity-status`, a `.detail-card`) answers "Who has it now": a muted label, the state's badge
  (`BadgeFor.ActivityState`) and one headline ending in a full stop, a quoted note when the last move carried one
  (`.activity-status-quote`, a return's or a decline's, its writer in `<cite>`), a body, a muted meta line (a late
  filing), and the page's one action for that state (`.activity-status-action`). Its 4px stripe says whose move it is:
  the viewer's is `.detail-card--emphasis` (the action blue), someone else's `--others` (the control edge), `--done`
  green, `--declined` red; its frame is every card's hairline. The viewer's own moves are verb phrases by key
  (`ActivityPageModel.MovePhrase`): "Record the discussion, or return it with a note Sipho Ndlovu will read." The words,
  by holder (`ActivityHolderDto`):
  - the author's draft: "With you. Not submitted yet." · "Finish the request and submit it. It is in nobody's inbox until
    you submit it."; returned: "With you. Sarah Botha returned it on 2026-09-29 15:30 SAST." + the note + "Change your
    reflection and submit it again." (the form's first section names the author's part); a log's draft names its move
    (`DraftWords`, T348): "With you. Not logged yet." · "Finish the teaching session and log it. Nothing happens to it
    until you log it.";
  - a person holds it: "With Fatima Khumalo since 2026-09-29 09:12 SAST." · "Nothing for you to do. You can cancel the
    request until Fatima Khumalo acts on it." and the quiet "Cancel request…"; to that person: "Your move. Sipho Ndlovu
    asked you on …"; a role holds it: "Nobody is named for the next step." beside the state's badge (T349);
  - closed: "Closed. Fatima Khumalo declined it on …" + their reason and, to its registrar only, "File it again, to
    someone else" (`/activities/new?from={id}`, E5); done: "Done. David Naidoo completed it on …" · "Rated 4. Credited 1
    item to PAED-001." and, to its registrar, "Open My progress".
- **The subtitle** names its people (`ActivityPageModel.Subtitle`, D5): "Sipho Ndlovu's request to Fatima Khumalo" (a
  review's too), "Sipho Ndlovu's reflection, for discussion with Sarah Botha", "Anele Dlamini's draft" with nobody named,
  and a draft cancelled before it was filed "Pieter du Plessis's draft, cancelled". **The filing** is the author's first
  move out of the initial state that leads on, or the create itself where the create files it (a type born in
  `requested`, or born logged; T148, G3): a born-logged journal club is not "a draft", a cancelled born-requested request
  was submitted, and its lateness is its create row's.
- **About** (`.details-list`): Registrar, the nominee by its field's label (Assessor, Supervisor or mentor, Reviewer), EPA
  with its title, the date by its date field's own label ("Date observed", "Review period to"; "Encounter" for a form
  with none; T347) (`EncounterDate.Label`), Filed ("2026-09-29, 20 days after the encounter (late)"), Credit
  ("None until it is completed", "None: a reflective exercise credits nothing", "1 item"). The form's version shows as
  "Form: Version n" only where a move's reason names it (T107), and the credit warnings (T108 credited nothing, T109
  across scales, a paused EPA's "its credit waits") are `.field-warning`s under Credit with no role: they are standing
  content (C13). An author's own draft, never filed, has only Registrar, Started, the date and Credit.
- **The action bar** (`.form-actions--moves`, under the sections; `ActivityWorkflowActions`) is the form's (§ Form
  system, "The action bar": the label rule, the running move and the phone layout are one rule on both pages): the move
  that leads on, filled, first; Save draft, outlined, on the author's draft (E3); Discard changes; any other move outlined (a move that needs a note is a toggle with
  `aria-expanded` and `aria-controls="note-panel"`); Cancel last, `.btn-quiet .btn-quiet--danger`, pushed to the end
  ("Cancel this draft…" on a draft; "Cancel request…" once filed). Cancel is offered to whoever the server offers it,
  not only the author: the demo types' cancel is `subject|field:assessor_user_id`, so their assessor has it last in the
  bar (G1). While someone else holds it, or a role does, it is the status card's action instead (C11;
  `ActivityPageModel.CancelOnCard`), and its dialog says whose inbox it leaves ("your" to its holder). Cancel always opens a `ConfirmDialog` whose safe button says what it keeps (`CancelLabel`: "Keep the request",
  "Keep the draft"); the focus starts there, returns to the opener on Keep, and goes to the result once cancelled.
  - A move the actor cannot complete from here is `.is-unavailable`, `aria-disabled="true"` and named by its reason in
    `.move-reasons`; never natively disabled, so it stays in the tab order, and its handler returns at once (A10).
    `aria-disabled` without `.is-running` is "cannot"; with it, "running".
  - Where the reader may write the hand-off field, the button, the check line and the locked section's owner line name the
    person the form's own picker names (`HandOffNameChanged`), from the first render, as Log an activity does: a nominee
    changed on the page names them at once, and a stored nominee the directory no longer offers ("(not on the current
    list)") is named nowhere, the button reading "Submit" alone (the build review's D1; Step A.6.6). Elsewhere the stored
    nominee (`HandsToName`), whom the reader cannot change.
- **The check line** (`SubmitCheck`) sits above the bar on the author's draft, in Log an activity's words (§ Form
  system): "When you submit: it goes to Fatima Khumalo's Activity inbox and stays Requested until Fatima Khumalo acts on
  it.", with the late clause counted as Log an activity counts it (`FilingLateness.DaysLate`, D6).
- **The result** of a move is its sentence in bold, then whose inbox it is in, plain; the notice Log an activity hands over
  is shown the same way (`ActivityPageModel.SplitResult`, D7). A move the reader made as someone other than its author
  (an assessor, a supervisor, a reviewer) is followed by what is left for them instead: see R3 below.
- **Who filled in each section.** A filled section's head says "Filled in by Sipho Ndlovu, 2026-09-29"
  (`ActivityPageModel.SectionAttributions`, handed to the form as `SectionAttributions`): the last person who moved the
  record out of a state in which they could write that section (its `editable_by` within the state's, both
  `subject|creator` when unset; a `role:` or `scope:` term matches anyone, since the page has no one's claims), with that
  move's date on the South African calendar; the create where the create is the filing; a cancelled draft names its
  author without a date. A locked section names who fills it in (§ Form system).
- **The note panel** (`.detail-card.note-panel`, `id="note-panel"`, `aria-labelledby="note-panel-title"`) opens under the
  bar for a move that needs a note. **One note panel for every move that needs a note; danger only for a move that ends
  the activity** (R4; T350, note 4, round 1 E2). Its words are `NotePanelWords`', the part being the first word of the
  form's first section (`ActivityPageModel.AuthorPart`): the heading "Decline this request", "Return this reflection",
  "Return this review"; the note labelled "Note for Sipho Ndlovu" (`id="note-in"`), its help under the label in
  `.field-help#note-help`, "Sipho Ndlovu reads it on the activity's page. It is kept with the activity's history."; the
  send "Decline with this note" (`.btn-danger`, the move ends it) or "Return with this note" (`.btn-primary`, it leads
  on); and the quiet "Keep the request" / "Keep the reflection" / "Keep the review". Focus (C10 a–c): the toggle moves it
  into the note; Keep hands it back to the toggle (`aria-expanded="false"`); a refusal of the note keeps the panel open
  with the note as typed, and its summary (`#note-summary`, `RefusalWords.ForNote`: "Not declined. It is still
  Requested.", "Not returned. It is still Awaiting discussion.") takes the focus, its one line "Note for Sipho Ndlovu:
  Decline requires a note." a link to `#note-in`. The note is `aria-required`, with no hidden "required" beside the
  eye's mark (A7), and `aria-describedby="note-help"`, then `"note-help note-msg"` once refused, never the summary (A8);
  the toggle's `aria-controls` is there only while the panel is (A9). Below 641px the send and Keep stack at 44px, the
  send on top (the bar's own phone rule).
- **Discard changes** with nothing to discard stays in the tab order, `aria-disabled` and `.is-unavailable`, and says why
  beside it: "Nothing to discard yet." in `ul.move-reasons.move-reasons--beside > li#why-discard`, which the button names
  with `aria-describedby` (T350, note 11; round 1, E4). `.move-reasons--beside` is a modifier of the built
  `.move-reasons`: it sits in the bar's row, not on one of its own.
- **R3 (T350, flow 04; R3-C-Activity, R3-Spec § 1, § 3, § 4): the result may carry the way on (`WayOn`); the live region
  holds the result's sentence and the count only. On a phone, a reader with a section to fill gets the request fold and
  About under the bar; every other reader keeps the page's order. Activity unavailable's link goes to the acting role's
  list, else Home.**
  - After a move the reader made as someone other than its author (an arm of the move's rule that is not the author's
    admits them, `ActivityActionDto.AdmitsOtherThanAuthor`, T351), the page reads `ListWaitingForYouQuery` once more,
    for its first row and its count, less the activity just moved (`Take: 1, ExceptActivityId`; R3-Spec § 7, T351).
    `#activity-result` holds `ResultSentence` in bold and `WaitingWords.MoreForYou`: "Completed. 1 more waits for you.",
    "Discussed. Nothing else waits for you.", "Returned to Sipho Ndlovu. Nothing else waits for you." (a move into a
    final state reads as that state, C1; a Return names the act and the registrar it went back to,
    `WaitingWords.ReturnedTo`, where "It is now Draft." named no act and read as the assessor's own draft; the status
    card still says Draft; T350 build review, D5). A move made as the author keeps flow 03's "It is in Fatima Khumalo's
    Activity inbox.". A read that fails is logged and costs only the count and the way on, never the result.
  - `WayOn` sits straight after the result, outside it: `section.way-on` (`aria-label="The next activity waiting for
    you"`) holds the next row (`WaitingList`, with "Waiting 8 days, since 2026-09-22 08:06 SAST."), then "Open the next"
    (`.btn-primary`, `aria-label="Open the next: <name>, from <registrar>"`) and "Back to <list>", the acting role's list
    by the owner table (`NavOwners.OwnerFor(typeof(ActivityView), role)`: Activity inbox for an Assessor), else "Back to
    Home". Nothing left: `p.way-on-none` with "Go to Home". No automatic advance (Q6). The result takes the focus; the
    row's own link is out of the tab order (`WaitingList.LinksOutOfTabOrder`), so the next Tab is Open the next (C10 d).
    Below 641px the way on's buttons stack at 44px.
  - A reader with a section to fill who is not the activity's author gets, below 641px, the filled sections folded
    (`ActivityForm.FoldFilledSections`, § Form system) and About under the bar: About is drawn twice, `.only-wide` where
    it always is and `.only-narrow` after the sections, the second's ids suffixed `-narrow`. The author's own draft and
    every reader with nothing to fill keep the one About in its place.
  - "Activity unavailable" goes to the acting role's list by the same owner table ("Go to Activity inbox" for an
    Assessor, "Go to My activities" for a Trainee), else "Go to Home".
  - The status card's region is named by its label, "Who has it now" (`aria-labelledby="activity-status-label"`, A10).
    It shows the rater no year minimum and no semester count, before or after rating (Q7).
  - Opened by a Committee member from the other-role line, nothing is lit and the trail is Home › the activity (§ 8).
- **The history** is a real `.clinic-table.history-table` in a `.table-container`, oldest first: Move, From → to, By,
  When, Credit. The create row reads "— → Draft"; a late filing says "Filed 20 days after the encounter" under its time;
  a note is its own row under its move, one `<td colspan="5">` ("Note: …"), so a long reason never squeezes the columns.
  A save that dropped a hidden field's value (T425) says so in the same line, "Removed when hidden: Supervising
  consultant" (labels joined "A and B", after the note on its own line when there is one; `.history-list` too): the
  fields only, never the values, which are on the row for an administrator. A draft save that dropped one has its own
  row: Move "Saved as a draft", From → to its state alone ("Draft"), Credit "—", and the line; it is no move, so no wait,
  decision, filing, credit or portfolio trail reads it.
  Every time is South African with its zone ("2026-09-29 09:12 SAST", `ActivityMoments.When`), and a line under the
  table says so. Below 641px (scoped to `.activity-page`) the table hides and a native `<details class="history-details">`
  ("All 3 moves", its summary 44px) holds the same moves as stacked `.history-row` blocks. The flex summary has no native
  triangle, so it draws a chevron (`.history-details-marker`) that turns down while open, at `--motion-fast` (A7).
- **Its states:** loading (a skeleton status card and grid, and a status "Loading the activity."), the load error and
  "Activity unavailable" (§ Alerts, validation, empty states). One `PageHeader` heads them all, its title changing, so the
  h1 FocusOnNavigate focused on arrival is the loaded page's (A5); the loading line's `role="status"` is always there,
  filled while it loads (A6). One `StatePanel` holds the three (its `LoadingContent` the page's own skeleton), kept across
  Try again: a retry that reads focuses the h1, one that fails again the alert (A3).

**Opened from a committee review's snapshot** (T361, flow 07; round 3 item 9): `?from=review-{id}&at=snap-{itemId}`
(`ReviewLinks`, both integers only). When the reader may read that review, "Back to Lerato Molefe · 2026 S2"
(`.return-link`, with the `arrow-left` icon) replaces the page's own back link, above the header, and lands on the
snapshot line (`/committee/reviews/{id}#snap-{itemId}`); the page takes `.activity-page--from-review`, which below 641px
hides the trail's back crumb, so there is one back link, never two, a 44px row there. A forged, unknown or unreadable
id leaves the page as it is and names nobody.

**Move to the current version of the form** (T171, D64): under the status card, beside Name another assessor's card and
built as it is, a `section.detail-card` (`aria-labelledby="current-version-title"`, `CurrentVersionCard`) with the
`h2.activity-card-title` "A newer version of this form", one sentence (`#current-version-body`: "This activity was filed
on version 1 of the form; the current version is 2. Moving it keeps what it holds and its history, and from then on it
follows the current form.") and one `.btn-primary`, "Move to version 2", described by that sentence. Drawn only when the
server offers it (`ActivityDetailDto.CurrentVersionMove`). Every answer, a refusal too, reads the page again and goes to
the result region: "Moved to version 2 of the form." in bold, or "Not moved." and the refusal's words, which name fields
and states by their labels (`CurrentVersionWords`).

### Form page

```
<PageHeader Title="…" />

<ActionResult @ref="_result">          @* what Save did; takes the focus once it is done (§ Button system, T234) *@
  <Alert Kind="success">…</Alert>
  <Alert Kind="danger">…</Alert>
</ActionResult>

<div class="form-container">
  <EditForm … >
    <ValidationSummary class="validation-summary-errors" />

    <div class="form-grid">
      <FormField Label="…"> <InputText class="form-control" /> </FormField>
      …
      <FormField Label="…" FullWidth="true"> <InputTextArea class="form-control" /> </FormField>
    </div>

    <div class="form-actions">
      <a class="btn btn-outline" href="…">Cancel</a>
      <button type="submit" class="btn btn-primary">Save</button>
    </div>
  </EditForm>
</div>
```

#### Invite a person (`/admin/invitations/new`, T373, flow 11, Q1)

A form page of its own, owned by Invitations (the owner table), in `.inv-page.inv-page--form`: h1 and tab "Invite a
person", "One person, one role. The registration link is shown here once, and emailed to them.", the T290 note before any
read. The form names no `aria-label` repeating the h1. Email, then Role as `fieldset.form-group.choice-row` of
`.form-check.review-type-choice` radios named by their label alone, each description a `p.page-subtitle.review-type-help`
outside the label in its `aria-describedby`, none chosen (College admin offered to the Administrator only); then only the
chosen role's fields: College; Institution read out for an Institutional admin, a select for the Administrator; Speciality
(starred where the role needs one; "Any speciality" and its help for a Coordinator or Committee member), then
Sub-speciality once a speciality is chosen ("Then choose its sub-speciality." until then). With nothing adopted, Speciality
says so with a link to Curricula (Curriculum adoptions until T392, flow 15, S4), and Issue stays for the roles that need none (N26). `FormActions`: Cancel (to
the list) and "Issue invitation". Opened with `?from=‹id›` (`OnboardingLinks.InviteFrom`) it is filled from a revoked
invitation (role and scope, the address empty and focused) or an expired one (all), re-read in scope; an id not the
caller's fills nothing and says nothing. Issued: the OneTimeLink with "Open Invitations", focused, then the form again,
empty, under h2 "Invite the next person". Refusals at issue (`InvitationIssueRefusedException`, M3): the scope sentences
under College, Speciality, Sub-speciality; an address an account holds or an active invitation names, under Email, naming
the holder and linking it only in the caller's scope (N15–N18).

#### Schedule a review (`/committee/reviews/new`, T364, flow 08)

A form page of its own, owned by Committee reviews (the owner table; Q1), with its own title, trail and h1, "Schedule a
review", and its subtitle "Put a trainee before a panel for a period. The review opens once it is created." Its content,
like every committee calendar page's, is wrapped in `.committee-calendar`, to which every phone rule of flow 08 is scoped.

- **Filled from the query** `?panel=&trainee=&period=&return=` (`ReviewLinks.Schedule`): Decisions due's Schedule names
  the row's own period, an ended one included (F1). Each value is taken only where the page offers it: the panels the
  caller may schedule on, the trainees the handler would accept on that panel, the six periods
  (`CommitteeReviewPeriods.Around`, the same as Decisions due, M5). Opened from Committee reviews with no query, Panel,
  Trainee and Period are empty and Trainee is disabled until a panel is chosen (C4).
- **Cancel goes back where the page came from**, read only through `ReviewLinks.ScheduleReturn` (Decisions due with its
  filters, or Committee reviews); a forged `return=` goes to Committee reviews.
- **The grid** (`.schedule-grid`): the fields (`.schedule-fields`), the refusal summary and the actions on the left, the
  Agenda aside (`.agenda-preview`) on the right from 1100px, the dashboard grid's line; below it the aside goes under the
  fields, before the summary and the actions (M9). The evidence window's From and To sit side by side while they fit
  (`.field-pair`).
- **Period's help** leads with "2026 S1 has ended. A review can still sit for it: sittings are often held after the period
  ends." when the period chosen has ended (F1). F6's semester-2 window line under it went with T429.
- **The Agenda aside is advice, never a gate** (C6). It holds one narrow live region (`.agenda-live`, `aria-live="polite"`,
  no `role="alert"` inside it, S6) with only the words that change; the optional lines and the notes sit outside it. It
  says, in order of precedence: a check-in's "A formative review carries no agenda: it decides no EPA."; **Already held**
  before Create, by the create's own seat check (`GetSchedulingSeatQuery`, `CommitteeReviewSeats.HolderAsync`; Q3, T309
  item 1), in the duplicate refusal's words, with "A formative check-in takes no seat: …"; the preview's failure, "The
  agenda could not be read just now." with Try again and "The review can still be created: …" (T338, T272); "No EPA will
  be on the agenda." with the handler's NothingToDecide sentence (S1); "No EPA will be on the agenda." with "This trainee
  starts being assessed at the first sitting after 2026-07-14: six months of training, as the College requires." when
  the sitting (Scheduled on, read again on each change) falls on or before the last day of the trainee's six full
  months of training (T430, `TrainingMonths.SixFullMonthsEndOn`); else the preview's count (`.agenda-count`) and what
  is due.
- **Before six full months, by hand** (T430): under the aside's notes, outside its live region, a checkbox row
  (`.form-check.review-type-choice.agenda-by-hand`) "Put the EPAs due on the agenda anyway", help "Each line will tell
  the committee it was added before six months of training.". Ticked, the preview is read again with the box kept (the
  focus stays on it) and adds "Put on the agenda by hand: this trainee's six months of training end on 2026-07-14, so
  each line will tell the committee it was added before them."; Create sends it
  (`ScheduleCommitteeReviewCommand.AssessBeforeSixMonths`). Unticked, the review is still created, with no agenda. A
  change of trainee, panel or period clears the box; a change of day keeps it. While the agenda is read again Create
  sends nothing (`aria-disabled`, never `disabled`). The review stores the tick and the six months' last day as
  scheduling read them (`CommitteeReview.AssessedBeforeSixMonths`, `SixMonthsEndOn`): Start plans by them and every line's
  note reads the stored day, so a programme start corrected later rewrites neither.
- **While the seat is held, Create is not offered**: the actions are a `.move-reasons--beside` line, "Create review is not
  offered: review #1 already holds 2026 S2 for Lerato Molefe.", Cancel, and "Open review #1" (named "Open review #1 of
  Lerato Molefe"). Choosing Formative check-in offers Create again.
- **Create** runs as § Button system says: "Creating…" with `.is-running` and `aria-disabled`, never disabled, a second
  press sending nothing; Cancel is a disabled button meanwhile, not a followable link (S6). Created, the page goes to the
  review, flow 07's page, whose h1 takes the focus.
- **Each refusal** is said in a summary above the actions (`.error-summary`, its title "The review was not created.",
  "Everything you chose is kept below."), each line "Field: message" linking to its field, the focus on the summary once
  drawn; and beside its field (§ Form system). The page's own checks are Wombat's words (T324): "Choose a panel.",
  "Choose a trainee.", "Choose the period the review sits for.", "Choose the day the window starts.", "The window ends
  before it starts. Choose a day on or after 2026-01-01.". A handler's own sentence shows as it is (S4); the race on a held
  seat re-reads the seat, so the aside turns to Already held, and the summary links a short "Open review #1". An
  unexpected failure is a fixed sentence, the failure to the log (T338).
- **Loading and the load error** (C11): the header at once, the form's shape with Cancel and no Create, then the form, or
  "Could not load what you can schedule. …" with Try again. A caller the command refuses outright (someone who also holds
  Trainee, T216) is told so in an empty card, and offered no form.

#### Admit ‹name› (`/admin/trainees/admit?userId=`, T373, flow 11)

A form page of its own (Q5, Q17), split from the trainee profile page, whose `?userId=` address now redirects here. In the
onboarding column (`.inv-page.inv-page--form`); h1, tab and crumb "Admit ‹name›", subtitle "Admit a registrar who is waiting
into the institution's curriculum." While it loads, when its read failed and for someone who holds Trainee (T290's note,
asked before any read), the page is "Admit a registrar": no name before the read (check rule 2).

- **Who is being admitted** (h2, `.detail-list`): Email (with `<wbr>` after the @), Institution, Invited as
  (`InvitationScopeWords.Disciplines`, "—" with none), Registered (the used invitation's day, "—" with none).
- **An existing account** (D61, T374; `AdmissionCandidateDto.IsExistingAccount`): the subtitle is "Admit an existing
  account into the institution's curriculum. Its other roles stay."; Who reads Scope (its own, in the same words) and
  Roles (labels, or "None") in place of Invited as; a role-less account chooses from every adopted curriculum ("This
  account holds no role, so … Admitting sets its scope from it."), one with roles chooses, or has read out, only those
  inside its scope, which it keeps; "When you admit:" adds a fourth line saying what it keeps
  (`AdmissionText.KeepsWhatItHolds`); Cancel goes back to its user page, where it came from.
- **Programme** (an `EditForm`, `aria-labelledby` its h2, `novalidate`): "* marks a field you must fill in."; the
  curriculum adopted for the invited sub-speciality read out (`dl.form-group`, `dd.readonly-value`, F1) with "Adopted at
  ‹institution› for ‹disciplines›, the invited sub-speciality."; only a registrar invited to none chooses, from a select
  starting "Choose a curriculum" (M14); Programme start * (today on the South African calendar); the Training year output;
  Expected completion (§ Form system); the check line (`.submit-check`, "When you admit:" over three lines, M06's variant
  before the programme starts); Cancel (back to Trainees, `?back=‹userId›`, whose Admit… takes the focus, T10) and
  "Admit ‹name›".
- **Nothing to offer** is standing content with no form: a warning `Alert` with no role and "Back to trainees": "No
  curriculum is adopted at ‹institution› for ‹disciplines›, so ‹name› cannot be admitted." when other curricula are
  (check rule 3), the institution-wide sentence when none is, and "This registrar belongs to no institution, so no
  curriculum can be offered." (M04b).
- **Refusals are the admission's own** (`TraineeAdmissionRefusedException`, S9): a stale tab's second Admit ("**Not
  admitted.** ‹name› already has an active trainee profile. Open Trainees", M09) and a deactivated account ("… Reactivate it
  under Users first.", M13) in the `ActionResult` at the column's top, focused; F4's beside Expected completion; a
  registrar not waiting, out of scope or unknown is the system's not-found panel, "Registrar not found" (M08). Anything
  else is logged and said in fixed words.
- **Admitted**, the page goes to `/admin/trainees?admitted=‹profileId›` (S8): Trainees reads the profile again in the
  caller's scope and says, in an `ActionResult` focused as it loads directly above the Waiting table, "**‹name› admitted
  to the ‹curriculum› (‹version›), training year ‹n›, from ‹start›.**" (bold, the system's first sentence) and, for a
  derived completion, in plain weight, " Expected completion ‹date›, derived from the curriculum window: change it under
  Edit." (`AdmissionText.AdmittedDerived`; T373 step 8). The address carries the id alone.
- **Trainees** (`/admin/trainees`) is the onboarding column too: "Waiting to be admitted" (h2 with "5 waiting") and
  "Current trainees" (h2 with "1 current"), both `DataTable` `StackWide`, then flow 13's "Completed and closed". Waiting's
  columns are Name (the row header), Email, Invited as, Registered and a row's one "Admit…" (`.col-actions--single`,
  named "Admit ‹name›"); the Administrator's adds Institution (check rule 6). Current trainees' are Name (the
  Administrator's with the institution under it), Curriculum and sub-speciality (`.person-cell`; the header
  `.col-wrap.col-wrap--curriculum`, floored at 7.5rem by the onboarding column's `.inv-page .clinic-table th.col-wrap`, which outranks `col-wrap--curriculum`'s 7rem, so its words never split from 901 to 1100px), Programme start
  (`.inv-when`: the date over "Training year ‹n›"), Expected completion and Edit.

#### Their institution's record (`/admin/institutions/{Id}`, T376, flow 12, I01–I08)

The Institutional admin's own institution, in `.record-page` (52rem): h1 and tab the institution's name, "Institution" before
the read and on a failed one (S9); trail Home › ‹name› (no owner row for them); subtitle "Your institution's name, short
code and contact email."; no header action. The form (`form.form-container`, `novalidate`, named by the institution's
name): "* marks a field you must fill in."; Name *, Short code *, Contact email (`type="email"`); then Status read out
(`dl.form-group`, `dd.readonly-value`, M8) over "Set by a Wombat administrator."; `FormActions` Cancel (to Home) and "Save
changes". **There is no `ValidationSummary`** (S22): the page's own checks and the command's typed refusals
(`InstitutionUpdateRefusedException`, by `Field`, never by its text) sit under their field, which is marked
(`aria-invalid`, `.input-validation-error`), described by the refusal and focused, the first one when several fail:
"Type a short code. The record was not saved." (I03), "Enter a valid email address, for example name@example.org." (I04,
what was typed kept), and the built "An institution with the same name or short code already exists." under Short code or
Name (I08). Saved, the result above the form takes the focus: "**‹name› saved.** Its contact email is now ‹address›."
(`<wbr>` after the @) or "… It has no contact email now." (I07). A failed read is `StatePanel`'s Alert, "Could not load the
institution. Nothing has changed. …", with Try again; an id outside their scope is Institution unavailable with Go to
Home (T400, Q17; until then Page not found). The
Administrator's view of the same route is below. **Committee review dates (T438), for both readers:** under the form, a
`section.user-section` of its own (h2 "Committee review dates", named by `aria-labelledby`), its sentence, what is stored
("The committee reviews on 15 May and 15 November." or "Not set: …, on 30 June and 31 December."), then its own
`form.form-container` (`novalidate`): a `fieldset.form-group` "Semester 1 review" holding Month (Not set, April to
September) and Day (Not set, 1 to 31) as `.form-select`s in a `.form-grid`, and `FormActions` "Save review dates". Its own
command (`SetInstitutionReviewDateCommand`), so the record's Save never sends it. Half a date, or a day the month lacks, is
refused under Day, marked, described and focused (S22); saved, the result above the form says "‹name›'s committee now
reviews on ‹day› and ‹day›." **`/admin/institutions/new` is the Administrator's alone** (S12):
`InstitutionCreate`, a page of its own under the `Administrator` policy, so an Institutional admin's is Access denied.

#### The institutions (`/admin/institutions`, `/new`, `/{Id}`, the Administrator's; T400, flow 18, Q5, R2-I01–I06, R3-I07–I16, I22)

- **The list** (`.people-page.institutions-page`, `StackWide`, stacked from 1150px, C1): subtitle "The institutions that
  hold Wombat's people and records."; by name, no pager (institutions are few); Name the row's header, Short code, Contact
  email ("None" muted where there is none), Status a badge (Active green, Inactive on the neutral `.badge-withdrawn`),
  Created the South African day (T24), Edit named for its row by `aria-label="Edit ‹name›"` (the visible word first, as
  `RowActionMarkupTests` holds every row action to an aria-label). Create institution is the header
  action once the rows have loaded (R2-I04); loading is "Loading the institutions." and a failed read the house sentence
  with Try again, focusing the h1 after it (S3).
- **Create institution** (`.record-page`): subtitle "A new institution is active from the moment it is saved, so its
  people can be invited."; no Back (the trail and Cancel). The mark line, then Name * and Short code *, each
  `aria-required="true"` with a visually hidden " required" after the mark, **never `required` and no `maxlength`** (S6,
  K14), and Contact email; each field's help under it ("Up to 200 characters.", "Up to 32 characters.", "Optional.").
  The page checks before anything is sent; each refusal is a `p.validation-message` under its field, **first in its
  `aria-describedby`** before the help, the first refused field focused (T378). A name or short code another institution
  holds is the command's field-tied refusal (`InstitutionUpdateRefusedException`, asked before anything is staged) under
  Short code or Name, naming no institution (R3-I09). Save lands on `CatalogueLinks.InstitutionCreated(id)`: the record,
  read in the caller's scope, writes "‹name› created.", focuses it and replaces its address without the token (K13).
- **The Administrator's record** (`.record-page`): h1, tab and last crumb the name; subtitle "KGK · Active" / "DEMO ·
  Inactive" (N2); no Back. The three fields with their help; Cancel (to Institutions) and Save, which **never asks**:
  there is no Active box. Then a **Status section of its own** (`section.user-section`, `h2` "Status", N4): the state on
  its badge and its sentence ("A new invitation can name it." / "No new invitation can name it. Its people, their records
  and the invitations already sent are kept."), and the one trigger the stored state allows, Deactivate… or Reactivate…
  (§ Button system). The results by name, in the result region above the form, focused: "‹name› saved. Its contact
  email is now ‹address›." (flow 12's words, T11), "‹name› deactivated. A new invitation can no longer name it.", "‹name›
  reactivated. A new invitation can name it again."; a failure is T23's fixed sentence, its first sentence bold. Typing
  not yet saved stays in the fields when the status changes (K17).

#### SSO mappings (`/admin/sso/group-mappings`, T376, flow 12, O01–O10)

In `.people-page`; h1 and tab "SSO mappings"; their subtitle "Which of your institution's sign-in groups give which
Wombat role. A change applies at each person's next sign-in." (the Administrator's as built, O02). Someone who holds
Trainee beside an admin role is shown T288's note and nothing is read.
- **No provider for their institution** (Q11, T326, O01): `section.detail-card.not-set-up` with its h2 "Institutional
  sign-in is not set up" (the key icon) and "Institutional sign-in is not set up for ‹institution›. A Wombat
  administrator sets it up; …", standing content with no live region (S23); no form and no list. The Administrator's
  no-provider card names the `Sso:Providers` setting, as built.
- **The form** (`form.form-container`, h2 "Add a mapping"): one provider is read out (`dl.form-group`, "The one provider set
  up for ‹institution›."), more are a select; External group ID *, Group display name *; Wombat role * (a select starting
  "Choose a role", the staff roles by label, Institutional admin offered to the Administrator only, Q19; its help "Staff
  roles only. Trainee and Pending trainee are never mapped: …"); Institution read out, the provider's (T288). Speciality and
  Sub-speciality appear only once the role uses them (S4): read out when the institution has adopted one ("The only ones
  ‹institution› has adopted."), a select otherwise, Coordinator and Committee member with "Any speciality". "Add mapping".
  A refusal of a posted role is the command's (`SsoMappingRefusedException`, `Field` Role), beside Wombat role, focused
  (O06: "Only a Wombat administrator can map a group to Institutional admin."). Added: "**Mapping added.** People in
  ‹group› get Assessor in Paediatrics / Paediatrics at their next sign-in.", focused, the form empty.
- **Current mappings** (h2 with its count): `DataTable` `StackWide`, the row header the group's display name over its id
  (`.person-cell`), Provider, Wombat role and scope (`.person-cell`), the Institution for the Administrator, and each row's
  Delete… an outline trigger named "Delete the mapping of ‹group› to ‹role›" (S22). Its `ConfirmDialog` (F8): "Delete this
  mapping?", "Delete the mapping of **‹group›** to **‹role›** (‹scope›)?", "From each person's next sign-in, belonging to
  ‹group› no longer gives ‹role›.", "The scope it gave stays.", "Keep the mapping" / "Delete the ‹group› mapping". Deleted:
  "**Mapping deleted.** From each person's next sign-in, ‹group› no longer gives ‹role›.", focused. None: "No group gives
  a role yet. Use Add a mapping to give one."
- **Mappings left from a removed provider** (S5; `SsoGroupMappingDto.ProviderGone`: no provider of that key serves the
  mapping's institution any longer): listed apart, read only for them ("Read only: its provider is no longer set up." in
  the Actions cell), the caption saying roles they gave remain and only a Wombat administrator can delete them; the
  delete command refuses them too. The Administrator deletes them.

#### Export portfolio (`/portfolio/export`, `/portfolio/export/{userId}`, T379, flow 13, E01–E20)

Two pages, one form (`ExportPortfolioForm`): the person's own export (`ExportPortfolio`) and a member of staff's export of
one registrar (`ExportTraineePortfolio`, its own component so it lights its owner by route, S2; the owner table).
`GetExportSubjectQuery` reads first and the page draws no form until it answers: while it reads, one card of still
`.skel-*` lines and "Loading this export." in the page's status region; a failed read "Could not load this export. Nothing
has changed. Try again, or come back in a few minutes." with Try again (`StatePanel`).

- **The titles** (the title rule): the own export is "Export portfolio" (h1, tab, menu item; Q17), subtitle "A PDF of your
  portfolio for the dates you choose: your progress, your STARs, your committee's decisions and your activities.", and,
  a page the menu offers, no trail (F4). The staff export is "Export ‹name›'s portfolio" (`PortfolioWords.ExportAction`,
  the header action's words, Q5), its crumb "Export portfolio", its subtitle "‹institution› · ‹curriculum› (‹version›) ·
  Training year ‹n›" (the year the programme ended in, for an ended one); "Export portfolio" while it reads and when it
  failed (N12).
- **The form** (`.export-page`, a 52rem column spacing the result and `form.form-container`, A2): From date * and To date *,
  both required, opening on the programme start and today on the South African calendar, or the last day of an ended
  programme (Q18); each hint names whose ("Your programme started on 2023-01-15." / "Lerato Molefe's programme started on
  2023-01-15."; "Today, on the South African calendar." / "Your last day in the programme." / "Lerato Molefe's last day in
  the programme."); no note under the dates (flow 20 removed `.export-note`'s "Exporting the same dates again gives the
  same file, until the record changes."; the rule stays in app.css, unused); Export PDF, "Generating..." and
  `aria-disabled` while the PDF is made, "Generating the PDF." in the status region. An emptied date is the page's own
  refusal ("Choose the from date." / "Choose the to date."); From after To the command's ("The start date must be before
  or equal to the end date.", its `ValidationException` mapped by its property to From, S6). Either stays under its
  field, `div.validation-message role="alert"`, the input `aria-invalid` and focused, the dates kept.
- **The result** sits above the form in `ActionResult`, focused, its first sentence bold and naming the file: "**Your
  portfolio exported: portfolio-….pdf.** The download should start automatically. Anyone holding the file can check it on
  Verify portfolio export." ("Lerato Molefe's portfolio exported: …" on the staff export), Verify a plain `<a href>`, a full
  navigation to the static page (S13). Any other failure is fixed words, "**The portfolio could not be exported just
  now.** Nothing was downloaded. Try again, or come back in a few minutes.", the exception to the log (T329).
- **Portfolio unavailable** (Q19): one page for every cause (refused, an id no account holds, an erased person, and at
  `/portfolio/export` a caller with no trainee profile, F6): h1 and tab "Portfolio unavailable", `.detail-card--empty`
  "This portfolio does not exist, or you cannot export it." and Go to Home; no form; drawn as Page not found is to the
  shell (`Page=`), so nothing is lit and no trail is drawn (S2). The command's "You are not authorized to export this
  portfolio." stays behind it: a refusal at Export PDF draws this page too.
- **The entry points** (F1, N5): "Export ‹name›'s portfolio" (`ExportPortfolioAction`) in the page header's actions of the
  trainee profile, the committee review (apart from the subtitle's progress link) and the registrar's programme page, only
  where the page's DTO says `MayExport`, the command's own check (`TraineeScopeResolver.MayReadAsync`): never offered where
  the export would be refused, never refused to an Administrator.
- At ≤640px, inside `.export-page`: the date controls 44px, Export PDF full width and 44px.

#### My data rights (`/account/data-rights`, T387, flow 14, R3-M01–M18)

One page for everyone signed in, `<div class="user-page data-rights-page">` under the header ("My data rights", "Ask for a
copy of your data, a correction or erasure, and read the answers. Stop the regular reminder emails."), three
`section.detail-card.user-section` with h2s in this order (Q4): Your requests, Make a request, Reminder emails (Q24). The
words are `MyDataRightsWords`'.

- **Your requests**: "No requests yet." over "You have not asked for your data, a correction or erasure. Make a request
  below." (`.detail-card--empty`), or a `DataTable` (`StackWide`, `.data-rights-table`) captioned "Your data rights
  requests, newest first": Submitted, the row header, in SAST to the minute; Type and Status by label, the Status a badge;
  Answer (`.answer-cell`): the decision, its South African day and its note in curly quotes, never who decided (Q5, T319):
  "Waiting for a decision.", "Approved on ‹day›: “‹note›”." (a Rectification adds "Being corrected; it reads Completed
  once done."), "Rejected on ‹day›: “‹note›”.", "Completed on ‹day›. Corrected: Account › Last name.", "You withdrew it
  before a decision."; a note that ends its own sentence takes no second full stop. Withdraw only while Submitted (Q14, no
  dialog), Download on a Completed Access or Export, each named for its row ("Withdraw the Export request made 2026-10-28
  00:01 SAST"; to the second where two of one type share the minute, N4; Download per type, N12).
- **Make a request**: the intro naming who decides ("Staff at ‹institution› decide it", or "The Wombat administrator
  decides it" for a person with no institution, M18); Request type * as a `fieldset.form-group.choice-group.choice-help-stack`
  of the four offered types (Q8: never Objection), none chosen as the page opens, each radio described by its
  `p.page-subtitle.choice-help`; Reason * (`aria-required`) with its counter "0 of 4,000 characters", counted in the
  browser, no `maxlength`; the next-step `.field-help`; Submit request. A refusal the page finds ("Choose the request
  type.", "Please provide a reason for your request.", "Give your reason in 4,000 characters or fewer.") stays under its
  field, `div.validation-message role="alert"`, the group `.is-invalid` and its radios `aria-invalid`, or the reason
  `aria-invalid` and `.input-validation-error`, described by the refusal first, then the counter (N17); the first refused
  field takes the focus and the values are kept.
- **Reminder emails**: the intro, the one checkbox "Stop the regular reminder emails" with its help (the three reminders,
  and the mail about one particular thing still sent, Q27, F7), Save. Its result says what the save did, "Reminder emails
  stopped." / "Reminder emails will be sent again.", or that it changed nothing, "Nothing changed: reminder emails are
  still stopped." / "… still sent." (N3, `ReminderEmailsSaved.Changed`).
- **Results** (M11, M13): one on the page at a time, in the section whose action it answers (Submit's and Withdraw's under
  Your requests' h2, Save's under Reminder emails', a failed submit's under Make a request's), each a fresh `ActionResult`
  that takes the focus as it is drawn; no h2 takes the focus. A failure is fixed words, the exception to the log (T329).
- **Loading** "Loading your data rights." over three still cards; a failed read "Could not load your data rights. Nothing
  has changed. Try again, or come back in a few minutes." with Try again, which focuses the h1 once the read succeeds.
- At ≤640px, inside `.data-rights-page`: the reminder checkbox's label a 44px row, and a stacked row's Withdraw or
  Download the row's width (`.user-page`'s rules give the rest).

#### Data rights requests (`/admin/data-rights`, T387, flow 14, R3-Q01–Q13, K02)

The staff queue, `<div class="people-page data-rights-requests">` under the header "Data rights requests" with the
subtitle saying whose requests (the caller's institution by name, "every institution" for the Administrator, or the
sentence without a place for a Coordinator set to no institution, S4). The words are `DataRightsRequestWords`'.

- **The filter** (flow 06's `.search-container`): Type and Status by label (no Objection, no UnderReview, Q8), applied
  with Show; Clear filters only once a filter is applied. Show, Clear filters, a page turn and a change of size answer in
  place, as Users does (review P2): the form, the table and the pager stay, and only the first read and Try again draw
  the loading state. Show, Clear and a page turn focus "Requests (‹n›)"; a change of size leaves the focus on its select.
- **The table** (§ Table system's data-rights tables): newest first, twenty a page, "Review" a row, named for its row (to
  the second where two of one type from one person share the minute, N4). No match is not empty: "No requests match"
  with what was asked; an empty queue "No requests" with whose.
- Stacks from 1100px (Q23). Loading "Loading the data rights requests."; a failed read is the fixed words with Try again,
  which focuses the h1 once it reads (N15).

#### A data rights request (`/admin/data-rights/{Id}`, T387, flow 14, R3-D01–D22, C01–C11, U01, U02)

A record page, one column of `section.detail-card.user-section` with h2s on `.user-page` (S21), not a details grid. The
h1 and tab are "‹Type› request from ‹name›" (Q12, F1: the live name, the pseudonym once erased); "Data rights request"
while it reads and on a failed read; "Request unavailable" for a null read (§ Alerts). The subtitle is "Submitted ‹time›
SAST · ‹institution›"; the crumb is the id (§ Breadcrumbs).

- **Request**: Requester (the pseudonym over "Erased ‹day›" as a `.person-cell` once erased), Email (not once erased),
  User id and Request id (`.request-id`), Type, Status (a badge), Reason. An erasure scrubs the reason the person gave,
  and each correction's value before and after, to "Erased with the person's data on ‹day›." (review S1); the page
  shows it as it shows any reason.
- **Decision** once decided: Decided by is the decider's name over the id (`.request-id`), Decided on, Note, Completed on.
- **Correction** on an approved or completed Rectification: the records table, and while it is approved "Record a
  correction" (the four records as described radios; the two names disabled for a name from an institution's sign-in,
  C11; Other's name field only once Other is chosen; Value before and Value after side by side, `.correction-values`),
  then Complete request. The inline "Open ‹name›'s programme" link in the programme start's help is 20px at 390, the
  inline-link exemption of WCAG 2.5.8 (review P10), as flow 13's Verify link is.
- **Decide** while the caller may decide: the help by type, Decision note * with its help and counter (§ Form system),
  then Reject and Approve, or Reject and "Approve and erase…" (§ Button system); primary on top at 390.
- One result at a time, in the section that acted, focused; no h2 takes the focus (M13, N18). A refusal found before a
  send stays under its field; a command's refusal shows in its section's result with the note or values kept.

### Dashboard page

> **Amended 2026-09-27, T335, flow 01** (R2-Landing-Assessor, -CM, -Loading, -Error, R2-Shell-Admin, -Assessor,
> R2-Phone-Folded; the round-2 review, S20 and S22(c); T329's Home half): Home is headed "Home", with no "Welcome" and no
> "Viewing as"; it has one header action per role, a loading frame and a load error; the switch line is gone to the
> sidebar. The cards are kept as they were, less the duplicates the boards drop, and belong to later flows.

Dashboards are a composition, not a standalone page pattern.

- **`Home.razor`** is the one routed page at `/`: the frame, then the acting role's dashboard (the `ActingRole` Routes
  cascades, § Acting role).
  - **Its heading is "Home"**, its nav label, and its tab "Home · Wombat" (D10). Until T335 it was "Welcome, {email}",
    under "Dashboard — Wombat": the top bar now names the person.
  - **Its subtitle is "{acting role's label} · Semester N, YYYY"** (`Navigation/HomeFrame.Subtitle`): "Assessor ·
    Semester 2, 2026". The semester is `AcademicPeriod.Containing` of today on the South African calendar
    (`QuotaCalendar.Today`, from the injected `TimeProvider`), the same "Semester 2, 2026" the progress pages and the
    committee's card name that day. It replaced "Viewing as {role key}". Someone with no role has no subtitle (D8).
  - **One header action for a role whose main job starts from Home** (A-Spec § e; `HomeFrame.ActionFor`), a primary
    button with its icon: the Trainee's "Log an activity" (`/activities/new`), the Institutional admin's "Invite a
    person" (`/admin/invitations`, where the invitation form is), and the Coordinator's "Start an MSF campaign" (MSF
    campaigns' new-campaign form, `/msf/campaigns/new`; 2026-10-05, T358, flow 06, Q6, review 26: until then a "Quick
    action" card). It is there from the first render, before the cards' read returns (R2-Home k5). Every other role has
    none: its main job is a card's row or a nav link, and a pending trainee can file nothing yet. The action is a link Home offers, so it too opens a page
    that admits the role. At phone width it is its own row **below the header's rule**, 44px tall and the page's width
    (`.home-action`), as R2-Phone-Folded draws it: the rule is drawn under the heading block instead of under the header
    (`.header-container:has(> .actions-cell > .home-action)`), so the action falls below it. Until the review of the t335
    branch it sat under the heading but above the rule, which this passage attributed to the same board.
  - **A header's actions stand on the heading's baseline** (`.header-container`'s `align-items: baseline`, every page):
    at `flex-start` they sat at the header's top, 16px above the heading, which kept the browser's own top margin (the
    heading has none in the header since the review of the t335 branch, § Typography).
  - **From 1024px a header's actions stay beside the title** (T394, flow 16, Q20): the header does not wrap, the title
    block takes the free width (`flex: 1 1 20rem; min-width: 0`) and the actions their own (`flex: none`), so a long
    subtitle wraps under the h1 instead of pushing Create EPA, Create college or Create curriculum under it. Below 1024px
    the header wraps as before.
  - **No switch.** The "You also act as … Switch view" line is gone: the sidebar's head offers the switch on every page
    (§ Acting role). A switch's one-time result still shows under Home's header (`ActingRoleSwitchAlert`, through
    `PageHeader`).
- **Role dashboards** live under `Components/Pages/Dashboards/` (`AdministratorDashboard`, `CollegeAdminDashboard`, `InstitutionalAdminDashboard`, `SpecialityAdminDashboard`, `SubSpecialityAdminDashboard`, `CommitteeMemberDashboard`, `CoordinatorDashboard`, `AssessorDashboard`, `TraineeDashboard`). Each one is a child component — **no `@page` directive**, **no `<PageTitle>`**, **no `<PageHeader>`**. Adding any of those would duplicate Home's header.
- **The frame while a dashboard reads, and when its read fails** (R2-Landing-Loading, R2-Landing-Error; T329). A
  dashboard that reads inherits `RoleDashboard<TSummary>` and draws its cards inside a `DashboardFrame`:
  - **Loading:** the header, the grid (`aria-busy="true"`) and every card's title render at once, each card a skeleton
    (`DashboardCard`'s `IsLoading`). Nothing is offered until the read returns: no card's content, no card that links.
    Until T335 the page showed a column of bare skeletons. A dashboard with two frames (the trainee's, pending or not)
    draws the acting role's until its summary says which.
    A status (`role="status"`, visually hidden) says "Loading your Home." while it reads: present from the first render
    and empty in it (and in the prerendered HTML), filled after that render while the read is out, and empty once it
    has answered, so the words are announced when they come (T350, C11; `LoadingStatus`, T352, A7).
  - **Failed:** one `danger` `Alert`, "**Could not load your Home.** Nothing has changed. Try again, or come back in a
    few minutes.", with a Try again button (outline, small, the `refresh-cw` icon) that reads again, and **no cards**: a
    card drawn empty says there is nothing, and a skeleton says it is still coming. The exception is logged, never shown
    (until T335 each dashboard printed its message, which for a database failure is EF's text, T272). Try again's button
    goes with the alert, so the answer (the cards, or the alert again) takes the focus once it has come: the frame is an
    `ActionResult` (§ Button system, T234): the region that replaces the error (T350, C10 e). Below 641px the card
    footers' buttons, every Try again and the pager's buttons are 44px tall (T350, C8).
  - **Guard the eager reads.** The frame renders before the summary, so a card's parameters are read while it is null: a
    title, stripe or count that reads it is written `Summary?.…` (Waiting for assessors' warning stripe and badge, the
    Registrars and Nothing filed badges, the invitations card's span; T358: "Targets by EPA" never names the semester, so
    the admins' coverage title, "Curriculum coverage" until it knew the semester, is gone), and a card's content only
    `@if (Summary is { } summary)`. `HomeFrameTests` renders every role's Home with a read that never returns, and with
    one that fails.
- **The cards** belong to later flows (S20); today's are kept, less the duplicates the boards drop:
  - **the pending registrar's Home is the wait card** (2026-10-20, T373, flow 11, P01–P09; F8): one `DashboardCard`
    "Awaiting admission" with the `hourglass` icon, spanning three, no stripe, the control edge (`Class="wait-card"`,
    `#card-awaiting`). Its lead names the invited speciality's programme and their institution ("…waiting to be admitted
    to the Paediatrics programme at Kgosi Kgari Teaching Hospital. Until then, nothing can be filed by you or about
    you."), and no discipline for a registrar invited to none (check rule 4). A `.detail-list`: Institution; Programme,
    "‹disciplines›, on the ‹curriculum› (‹version›)", the curriculum adopted for their invited sub-speciality (M2), no
    line with no scope (S5); Invited by, "‹name›, Institutional admin, on ‹the invitation's issue day›", only when the
    invitation was issued as an Institutional admin (`Invitation.IssuedAsRole`) and the issuer, read now, is neither
    deactivated nor erased (F3, check rule 7); Who admits you, "An Institutional admin at ‹institution›." with " If it is
    taking long, ask ‹name›." beside an Invited by line. Then "When you are admitted" (h3, `.account-steps`, four lines,
    the last naming their address) and "Meanwhile" with `.wait-links`: "Review your account" and "Open My data rights",
    each with the `arrow-right` icon, 44px below 641px. Read inside Home's one read (`PendingAdmissionDto`), so a
    failure is `DashboardFrame`'s "Could not load your Home." (P09).
  - **the Assessor's Home is two cards** (2026-09-30, T350, flow 04, R1; R3-C-Home), each the Activity inbox's own read,
    so a card and the section it opens cannot disagree (T297):
    - **"Waiting for you"** (`#card-waiting`, spanning two): the inbox's first five rows, from the same read
      (`WaitingForYou`) and in the same order and words (`WaitingList`, `WaitingWords`): each row its link ("Type · EPA
      · date", then "from <registrar>"), its state's badge with "Overdue" beside it, never in its place, and "Waiting 8
      days". `WaitingList` is `NeedsYouList`'s row (§ List page) with an overdue edge: `.needs-you-row--overdue` puts
      the warning colour on the stripe. Over the rows the rule line, "Oldest first. Overdue once it has waited 7 days." (the number is
      `AssessorDueDays`); past five, "20 more wait in the Activity inbox." (`.waiting-more`); at its foot "Open Activity
      inbox". The count is the title's badge in words, "2 waiting, 1 overdue" (`DashboardCard`'s `BadgeWords`), and
      there is no "0" badge: empty, the card says "Nothing is waiting for you." (`.card-empty`). The stripe is the
      warning one when any row is overdue, in place of the emphasis one, never both (`DashboardCard`'s `Warning`).
    - **"Recent decisions"** (`#card-decisions`): the five newest decisions (`DecidedByYou`'s first page), each linked
      by its full name with "from <registrar>", its decision's badge over its South African day (`.decided-list`,
      `.decided-row`, `.decided-meta`, `.decided-date`); "All your decisions" to the inbox's second section
      (`/activities/inbox#decided-h`); empty, "No decisions yet.".
    Until T350 the first card was "Waiting for your rating", ten rows each its type and its trainee with "Overdue" in
    place of the state, and "Open inbox →"; before T335, "Pending requests", "Awaiting your review" and an Actions card
    were three ways to one inbox.
  - **A Home may carry one line about another held role's waiting work** (T350, R1; note 7, E4, C12): the other-role
    line (`OtherRoleLine`, `section.alert.other-role-line`, named "Waiting for you in the Activity inbox"), between the
    header and the acting role's dashboard, only for someone who holds Assessor and acts in another role, and only when
    work waits: "1 activity waits for you in the Activity inbox, and it is overdue: <name>, from <registrar>, waiting 8
    days." / "3 activities wait for you in the Activity inbox; 1 is overdue. The oldest: …" / "1 activity waits for you
    in the Activity inbox: …, waiting less than a day.", warning-tinted when any is overdue, info otherwise. Its one
    action, "Open it" or "Open the oldest", opens the activity; **the line holds no switch** (the sidebar's is the one
    way to change role). It names no role, since the read counts every arm that is not the author's. A failed read
    draws no line and is logged: it is never a Home error, which the frame owns. `Home.razor` places it above every
    role's dashboard (it draws only for an Assessor acting as another role); flow 04 owns its words.
  - the Administrator's job status is in System health only (spanning two), beside Users across institutions. The
    Maintenance card, four nav links over again, is gone; its fifth, Curriculum progress, is a header link on Curricula,
    the page that owns it, for the Administrator its page admits;
  - the Trainee's Actions card is gone: its Log an activity and Request an assessment both opened `/activities/new`,
    which the header now offers.
  - the Trainee's "Activity inbox" card is **Needs you** (2026-09-29, T342, flow 03, E8; R3-C-Mine "home-card"): exactly
    My activities' Needs you, the same `NeedsYouList` rows in the same words, read by the same code (the summary's
    `NeedsYou` is `ListNeedsYouQuery`'s read, `NeedsYou.ReadAsync`; T297's rule, restated). It lists the first five and
    counts them all, its count a badge read as words (`DashboardCard`'s `CountWords`, "2 items"); its foot is "Open My
    activities" (`/activities/mine`); empty, it says "Nothing needs you. Requests you have filed are in My activities."
  - **the Trainee's Home is four cards** (2026-10-04, T355, flow 05, R1; R3-C-Home), in this order: **Your targets**
    (`#card-targets`, spanning two, the emphasis stripe, Lucide `target`), **Needs you**, **Recent decisions**
    (`#card-decisions`, spanning two) and **My authorisations** (`#card-stars`, `award`). One read behind the frame
    (`GetTraineeDashboardSummaryQuery`), so a failure is Home's one load error; nothing moves the focus on load.
    - Your targets: "Training year N — it sets the minimum level each encounter is judged against." (`.targets-line`);
      the two figures in My progress's words ("1 of 10" over "EPAs met this semester", "0 of 5" over "EPAs met in 2026";
      `ProgressWords`), only while a target of either kind applies; the card's notices (`.targets-note`, from
      `TraineeHomeWords`: every target met, started part-way, not started, ended, no curriculum, no EPA in use); then
      "Furthest short" (`h3.progress-group-label`), a `ul` of `li.progress-row.progress-row--link`: the five EPAs
      furthest short, largest shortfall first, then by code. Each row is its own link to its EPA page
      (`a.progress-row-link`, `ProgressLinks.Epa`), named "Code — Title", with its bar and then its figure and date
      under the name, never beside it ("0 of 3 this semester · 3 more by 2026-12-31"; `ProgressWords.ShortRow`; December
      reads the same, T429); a bar never stands without the
      words. Footer: Open My progress.
    - Needs you: flow 03's `NeedsYouList`, unchanged; its "Open My activities" is Home's one way to My activities.
    - Recent decisions: the registrar's own requests that someone else last moved and that are finished (a terminal
      state of the pinned workflow) or have no move left: Completed, Discussed, Signed off, Declined, Accepted, Reviewed,
      Approved, Verified, Rejected, and any other terminal state (`DecidedOnYours`). Newest decision first, five rows,
      no footer. Each row: `ActivityLink` ("Type · EPA · date", "to <assessor>" under it; the assessor joins the name
      when two rows would share it), the decision's badge (`BadgeFor.ActivityState`: `badge-completed` for a finished
      state, `badge-declined` for Declined and Rejected) and its day, then one line by kind (`.decided-note`,
      `CountLineWords.ForDecision`). The count line follows one rule with the completed card's sentence: the activity's
      own window, named when it is not the current one ("PAED-001, Semester 1, 2026: 3 of 3, met."), the current one as
      "PAED-001: 3 of 3 this semester, met."; "Credits nothing." wherever it credited nothing; "Its credit to PAED-012
      waits while the EPA is paused." where it is paused and credited nothing; "File it again, to someone else" for
      Declined alone, named for its row ("File it again, to someone else: Mini-CEX (Paediatrics) · PAED-002 ·
      2026-09-13"). MSF records are not listed. Flow 04's classes (`.decided-list`, `.decided-row`, `.decided-meta`,
      `.decided-date`) plus `.decided-note`. Empty: "No decisions yet." (`.card-empty`).
    - My authorisations: the standing summary in the panel's words (`.stars-summary`, `StandingWords.YearLine`: "2 at
      or above · 1 below · 12 with no decision, of 15 EPAs"), then each STAR below its level or expiring within 30 days,
      by code, a link to its EPA page named "Code — Title" with its line under it ("4, below training year 4's level of
      5 · expires 2026-10-23"; `.decided-row`, `.decided-note`). With no STAR: "No STAR yet. When the committee issues
      one, it shows here against training year 3's level."; on an ended programme "No STAR yet.". Footer: Open My
      authorisations. The card's title is the page's name.
    - A card is never one link around other links; a card's rows are its links (T280). No MSF on Home. No Upcoming
      deadlines and no Recent activities (Q3; T298): a date is shown on the row it belongs to.
- **The oversight Homes** (2026-10-05, T358, flow 06; R2-Home; Q1, Q3, Q5, Q6, Q10; E3–E6): the Committee member's,
  both speciality admins' and the Coordinator's, each one read behind the frame (`DashboardFrame`), read as that Home's
  own role in its scope (`ProgrammeScope`, E4: the Committee member and the Coordinator the institution, the admins the
  speciality's or sub-speciality's registrars there), never the union of the roles held. Each preview card is the first
  five rows of the list it previews, read by that list's own reader, so a card and its page cannot disagree.
  - **Committee member:** Registrars (`#card-registrars`, `users`, spanning three) and Targets by EPA
    (`#card-epa-targets`, `book`, spanning three).
  - **Speciality and Sub-speciality admin:** Waiting for assessors (`#card-waiting-assessors`, `clock`, spanning three,
    the warning stripe when any is overdue, else the emphasis one), Registrars and Targets by EPA. "Pending reviews",
    "Trainees in programme" and every "inactive" are gone.
  - **Coordinator:** Waiting for assessors (spanning two), Nothing filed in 30 days (`#card-nothing-filed`,
    `clipboard-list`) and Invitations nearing expiry (`#card-invitations`, `calendar`; the role by its label, "expires
    2026-10-07", its rule line with rows only; spanning the row once it has one). "Stalled requests" and "Quick action"
    are gone.
  - **The link rule.** Every row on an oversight Home is its own link to the one record behind it: a registrar's name to
    the registrar's page, an EPA's name to Programme trainees filtered Short on the EPA, an activity's name to its page;
    an EPA every registrar has met is text. A card is never one link around other links (T280). A card that previews a
    list shows its first five rows, then "n more in <list>." ("3 more in Programme trainees.", "9 more wait in Waiting
    for assessors."), and its foot opens the list, empty included, whenever the list is in the menu: "Open Waiting for
    assessors", "Open Programme trainees", "Open in Programme trainees". Targets by EPA has no foot.
  - **The counts are badges in words** ("2 waiting, 1 overdue"; "5 registrars", "1 registrar"), none when there is
    nothing. Work waiting on someone keeps `badge-submitted`; a count of people takes `badge-draft` (`DashboardCard`'s
    `BadgeTone`, D10).
  - **Waiting for assessors' rows** are `WaitingList`'s staff reading (`WithNominee`): flow 04's row, then "With
    Mohammed Patel" on its own line above "Waiting 8 days" (E6). Its rule line is "Oldest first. Overdue once it has
    waited 7 days. Its assessor is emailed after 5.", both numbers the settings'. No reminder is sent from Home.
  - **Registrars** (`Shared/Programme/RegistrarRoster`, `.roster-row`): the name over the training year, then My
    progress's two figures in their own columns; an exempt registrar the badge "Exempt this period" and why, in words
    (`.roster-exempt`). Nothing filed's rows are the name over "Last filed 2026-09-12 · Training year 2", no figures.
- **Every role has its own case in Home's switch**, and the dashboard it picks admits the role (T261). Until then a
  CollegeAdmin fell through to the trainee's dashboard: "No curriculum assigned yet", beside links to pages that refuse
  a CollegeAdmin. PendingTrainee shares the trainee's dashboard, which branches on it. A signed-in user who holds **no
  role** is not given a role's dashboard either, and Home shows no subtitle. A record holder's Home (the
  `trainee_record` claim, T252; a graduate or a registrar who withdrew, D54) is one emphasised card, "Your training
  record" (T379, flow 13, Q1, S9; R3-H01, R3-H02), `Dashboards/FormerTraineeRecordCard` under `DashboardFrame` (so its
  loading and its load error with Try again are every Home's), read by `GetFormerTraineeHomeQuery`: led by the end and its
  day (`p.ended-line`, "You completed your programme on 2026-10-26." / "Your programme ended on 2026-10-24."), the record
  kept read-only ("Your record is kept, read-only: no target applies to you any more."), then the record's pages
  (`ul.record-links`), each its page's title as the link with a line under it that describes it (`.record-link-why`,
  Q23): My progress, My authorisations, My activities, Export portfolio. My authorisations only where a ratified STAR
  decision exists (F6), its count "in force" ("Your 15 STARs in force, each with its certificate to download.", "None of
  your STARs is in force now; My authorisations lists them."); with none, the row is plain text (`.record-link-plain`
  "STARs", `.record-link-none` "No STAR was issued to you, so there is no certificate to download."). No subtitle, no
  header action, no arrow. A former trainee with a staff role keeps that role's Home and its dashboard, with no record
  line (Q25; R3-H03): the personal links carry the record. Anyone else with no role (an administrator removed the last
  one), and a record holder with no ended programme to show, gets one "No role assigned" card with no link, since no page
  is theirs to open (R3-H04).
- **Each dashboard names the roles it is for in `[Authorize(Roles = …)]`.** Blazor enforces `[Authorize]` on a routed
  page only, so on a dashboard it is a statement the test reads, not a gate. A dashboard with none, or a bare
  `[Authorize]`, would be judged as admitting every signed-in user; the test refuses both.
- **Every link on a dashboard opens a page that admits the dashboard's role** (T261), the nav's rule (§ The NavMenu).
  `DashboardLinkAuthorizationTests` renders Home for a holder of each role and judges every link on it with the nav
  test's `PageAccess.PageFor` and `RefusalOf`. It also checks that each dashboard's renders draw every `href` it can
  draw: those its own source declares, and those declared by every Wombat.Web component it names and by the components
  those name (the shared `EpaTargetCoverageList`, say). So a link in a branch the test does not reach, in the dashboard
  or in a component it uses, fails until the test's `DashboardSender` fills that branch; the sender fills every list a
  dashboard shows. An `href` that only passes on the component's own parameter (`DashboardCard`'s `href="@Href"`) is
  judged where the caller sets `Href`, and an SVG `<use href>` is no link. A
  link to a page the role cannot open is removed or pointed at one it can: the Coordinator starts an MSF campaign rather
  than issuing an invitation, and the InstitutionalAdmin's quick links are Users, Invitations, Curricula (Curriculum adoptions until T392) and
  Entrustment decisions, not the Administrator's Institutions or the College's Specialities.
- **`/dashboard/switch/{role}`** (`ActingRoleSwitch`, mapped in `Program.cs`) stores the acting role with the account and 302s to its return address or `/` (§ Acting role). It never renders UI directly. Every way a user reaches a dashboard goes through Home.

So a dashboard `.razor` file looks like this:

```razor
@using System.Security.Claims
@using MediatR
@using Wombat.Application.Features.Dashboards.{RoleName}
@attribute [Authorize(Roles = "{RoleName}")]
@rendermode InteractiveServer
@inherits RoleDashboard<{RoleName}DashboardSummaryDto>

<DashboardFrame IsLoading="IsLoading" Failed="Failed" OnRetry="LoadAsync">
  <DashboardCard Title="…" Icon="…" IsLoading="IsLoading">
    @if (Summary is { } summary) { … }
  </DashboardCard>
  <DashboardCard Title="…" Icon="…" Emphasis="true" IsLoading="IsLoading" Count="@(Summary?.…)"> … </DashboardCard>
  <DashboardCard Title="…" Icon="…" Span="2" IsLoading="IsLoading"> … </DashboardCard>
</DashboardFrame>

@code {
  protected override IRequest<{RoleName}DashboardSummaryDto> QueryFor(ClaimsPrincipal user) => new Get{RoleName}DashboardSummaryQuery(user);
}
```

Inline `style="..."` is acceptable inside a dashboard for a per-instance value — `style="width:@percent%"` for a progress
bar fill — never for layout a class names: a row is `.list-row`, a row of buttons `.actions-cell` and a row of figures
`.dashboard-metric-row` (T328; 2026-09-27, T335, flow 01, which promoted the badge-row that had spread to four
dashboards).

Every dashboard uses `.dashboard-grid` + `DashboardCard` + the `.dashboard-metric` / `.progress-bar` primitives (the status dots retired, T400). Role-specific content lives inside the cards; the grid and card shapes do not.

A dashboard that reads nothing (the CollegeAdmin's, a card of links to the national catalogue it authors) has no query,
no `DashboardFrame` and no `@rendermode`: the grid and its cards are the whole file.

**Their Home** (2026-10-23, T376, flow 12, lane U; Q7, Q8, S19, M7, K24; T291 items 4 and 8): People, Curriculum and
Your institution, every count their institution's, and no Quick links (each card's footer is its way on). **A waiting
line above the cards, only while something waits** (flow 06's oversight line is the precedent): an info `Alert` with no
role, not a live region (S23), "5 registrars are waiting to be admitted. Nothing can be filed about them until then."
with its first sentence bold and "Open Trainees". People: each role held, a count and its label as **one link**
(`a.dashboard-metric` in `.dashboard-metric-row`, the label underlined in the link colour, the count inside the link's
name) to Users filtered by that role; the footer's note on the left ("15 accounts.", "1 account: yours.": distinct
accounts, those with no role included; `.dashboard-card-footer .field-help`) and Open Users. Curriculum: the adopted
specialities and sub-specialities (not the College's catalogue) and each adoption's line ("Paediatrics / Paediatrics,
from the CPSA's Paediatric EPA Curriculum (11.1).", or "Nothing is adopted yet. …"). Your institution: a `.detail-list`
of Name, Short code, Contact email and Status over "Set by a Wombat administrator.", which wraps inside the card (M7:
their card's `.dashboard-grid .home-institution-list`, not the Trainee's lists, is `minmax(0, max-content) minmax(0,
1fr)`, its `dd` breaking anywhere), and Open ‹institution›. Below 641px the metric links and the footer links are 44px.

**The Administrator's Home** (2026-11-11, T400, flow 18, lane A; R3-H01–H12; Q1–Q4, Q13, Q14, Q18, T8, T9, T13, T14, S1,
S2, S5): two cards in `DashboardCard`'s markup, each a section named by its `h2`; no System page (Q1).
- **System health** (`Span="2"`): `ul.health-list` of three `li.health-line` in fixed order, Database, Mail, Scheduled
  jobs (T8). Each is `span.health-line-name` (the name, a visually hidden ":" so it reads "Database: OK", N7, then its
  badge) beside `div.health-line-text` (its sentences as paragraphs; the jobs that need the Administrator as a list under
  "Three jobs need you:"). **A time in a sentence never breaks** (T400's replay found "2026-11-" over "12 08:37 SAST" on
  Mail and "2026-" over "11-12 06:00" on the jobs line): each one, "2026-11-12 08:37 SAST" or the database's "21:39 SAST",
  is a `span.nowrap` inside its sentence's paragraph (`AdministratorHomeWords.Runs`), so the paragraph still reads as one
  sentence. The state is a word on a badge, never a dot (S5): OK green; Failing and Unreachable red; Not
  configured and Disabled amber (N3); Overdue `.badge-overdue`; Not read grey. The jobs' badge takes the worst word,
  Failing, then Overdue, then Disabled. No line is a live region, and no sentence holds a link: the card's links are
  outline buttons in its `.dashboard-card-footer` (S1), "Its runs" (to Run history filtered to the one failed job,
  `JobLinks.RunsOf`, with a visually hidden ": ‹key›, failed") only when one job has failed, then "Scheduled jobs".
  The Mail line reads the mail outcomes table (Q18), so a restart keeps it; the jobs line judges each job by the
  scheduler's own rule (`JobSchedule`; a job still running is neither failing nor overdue, K4).
- **Accounts** (`Emphasis`): `.dashboard-metric` "24" / "accounts", "Every account Wombat holds but an erased one." and
  "None is locked." or "‹n› are locked and cannot sign in now."; no breakdown (Q14); Users in its footer.
- **Each part is read on its own** (K11, T9): with the database down the Database line reads Unreachable with the moment,
  and every part that needs the database reads Not read, "Not read: the database did not answer.", **with no footer on
  a card or line that reads Not read** (R3-H08); the Mail line with no mail server is configuration and still answers.
- **Widths** (S2): one column to 900px; two tracks from 901 to 1099px; three from 1100px, System health spanning two. Its
  list is under 30rem (the `health` container) from 1100 to **1112px**, so there the name and badge sit on one row over
  the sentences, and from 1113px each line is the name and badge in a 10rem column beside the sentences; from 900px down
  the card is the column's width and the list wide again where the card allows. Below 641px the footer's buttons are
  44px and the footer wraps.

### Acting role

(2026-09-27, T335, flow 01; R2-Rules § 1–2; D1, W-010; T317.) A person who holds several roles acts as one of them at a
time. **The acting role chooses only what the frame shows**: the navigation, the landing (Home's dashboard) and the head.
Access is the union of the roles held and never changes with it: a page any held role admits opens whatever the acting
role, and following a link inside Wombat never switches it.

- **The rule.** The role stored with the account (`WombatIdentityUser.ActingRole`) while the person holds it; else the
  first role they hold in `DashboardPriority.Order` (Administrator, College admin, Institutional admin, Speciality admin,
  Sub-speciality admin, Committee member, Coordinator, Assessor, Trainee, Pending trainee); else none, and a person with
  none gets no "Acting as" head and no switch. It is **remembered per account, across sign-ins**, never in the browser:
  the next person to sign in on the same browser lands by the precedence (T317).
- **The resolver.** `Navigation/ActingRoleResolver` is the one implementation, a pure function of the stored choice and
  the roles held, which returns an `ActingRole` (the role, and every role held in precedence order). The choice reaches
  it as the sign-in cookie's `acting_role` claim (`WombatClaimTypes.ActingRole`, issued by
  `WombatUserClaimsPrincipalFactory`), so **the shell reads no database**. `App.razor` resolves it once per request from
  `HttpContext.User` and passes it to `Routes` as a parameter; `Routes` cascades it with `IsFixed`. Components take
  `[CascadingParameter] ActingRole`; nothing reads a cookie or `IHttpContextAccessor` for it inside a circuit.
- **The endpoint.** `GET /dashboard/switch/{role}?returnUrl=<local path>` (`Navigation/ActingRoleSwitch`), a GET so an
  email's link can use it (W-010), for a signed-in user only. A role the person holds is written through `UserManager`
  and the cookie issued again (`RefreshSignInAsync`); an unknown or unheld role writes nothing and says nothing. The
  return address is followed only when `LocalUrl.OrNull` passes it (one slash, not `//` or `/\`, no control
  character); anything else lands on `/`, the new role's Home. A character above U+007E is percent-encoded as UTF-8, as a
  browser sends it: as it arrived, decoded from the query, it went into the `Location` header, which Kestrel refuses
  outside printable ASCII, and the answer was a 500 (2026-09-27, T335, flow 01; the review of the t335 branch). Every
  caller of `LocalUrl` shares it: the sign-in, the institutional sign-in's callback, the link page, the session's end.
  The sidebar's switch is the same link without a return address. A session whose security stamp has changed is signed out, never given a new cookie. Not audited: it grants
  nothing.
- **Every switch link is a full page load:** `data-enhance-nav="false"`, `ActingRoleSwitch.Url(role, returnUrl)` for its
  address. On a static page (`/portfolio/verify`, `/msf/respond`, `/Error`) enhanced navigation would otherwise fetch
  the landing page and patch it in place, where `autofocus` does not apply, `FocusOnNavigate` takes the h1, and no fresh
  circuit starts. In a circuit the router cannot route the address, so it loads in full anyway.
- **The result.** After a switch that changes the frame, the page it lands on says so once, under its header:
  `ActingRoleSwitchAlert`, which `PageHeader` renders, shows an `info` `Alert` with `role="status"` inside an
  `ActionResult` with `FocusOnLoad`: "You are now acting as Assessor." Away from Home it adds an outline small link,
  "Switch back to {previous role}", to the same endpoint with this page (path and query) as the return address. The
  words and the link are an `.alert-row`: the words grow, so the link sits at the right (R2-Detail-Email).
  - The word travels as a short-lived HttpOnly, SameSite=Lax cookie, protected with Data Protection, bound to the
    account and taken once (`ActingRoleSwitchResults`). `App.razor` takes it and passes it to `Routes`, which cascades
    it; a forged, expired, replayed or someone else's word shows nothing, and so does one whose new role is not the
    acting role. Sign-out deletes it.
  - The first in-circuit navigation leaves the page, and the word with it.
  - Its focus wins over `FocusOnNavigate`'s h1: `FocusOnNavigate` sits beside `AuthorizeRouteView`, so it renders, and
    sends its focus, before any component of the page (`ActingRoleSwitchAlertTests`).
  - It works on an interactive page (the prerender and the circuit each show it) and on a static one.
  - **Said by one circuit** (2026-09-27, T335, flow 01; the review of the t335 branch). `Blazor.resumeCircuit()` starts a
    new circuit from the page's own descriptor, `Routes`' parameters and the word included, so a resumed page said it
    again. The word carries the switch's nonce, and the first circuit to render it records it with
    `ActingRoleSwitchResults.SayInCircuit` (for eight hours, longer than a circuit's state is kept to be resumed); a later
    circuit given the same word says nothing (`ActingRoleSwitchAlertTests`).
- **Names.** A role is shown by its sentence-case label, `WombatRoleLabels.For` (Domain): "Committee member", never
  "CommitteeMember". The signed-in person is shown by `ClaimsPrincipal.GetDisplayName()`, the `display_name` claim
  ("FirstName LastName", or the email when the account has no name), never read from the database by the shell.

### Account / auth page

> **Rewritten 2026-09-28, T339, flow 02** (`design/flows/02-sign-in-and-account/round-3/R3-SI-*`, `R3-LK-*`, `R3-FG*`,
> `R3-CP-*`, `R3-Spec`; round 2's boards for what round 3 did not redraw; the round-2 review, C1–C9 and E1–E11). The
> account pages are sign in, sign out, link your institutional sign-in, forgotten password, reset password (T340) and
> register, each on **the auth card** in `AuthLayout`; and My account and change password, **in the shell**. There is no
> separate "Page-level patterns (Account)": everything about these pages is here.

```
<div class="account-form-container">                       @* the auth card, in AuthLayout *@
  <div class="account-brand"> the mark at 56px + .account-brand-text "Wombat" </div>   @* sign in and Register *@
  <p class="account-purpose">Work-based assessment for specialist training.</p>
  <h1>Sign in</h1>                                           @* the page's one h1 (§ Typography) *@
  @* one slot: a refusal <Alert Kind="danger" Id="login-error" tabindex="-1" autofocus>, or a notice
     <Alert Kind="info" Role="status" Id="login-notice"> *@
  <div class="sso-providers"> a.btn.btn-outline.sso-button, building-2 + "Sign in with …", one an institution </div>
  <div class="sso-divider"><span>or sign in with your email and password</span></div>
  <form method="post" action="/account/login/submit">
    <AntiforgeryToken />
    <div class="form-group"> label + .form-control with its autocomplete token </div>
    <PasswordField Label="Password" Id="login-password" Name="Password" Autocomplete="current-password" Required="true" />
    <div class="form-check"> Remember me </div>
    <FormActions><button type="submit" class="btn btn-primary">Sign in</button></FormActions>
  </form>
  <a class="account-link" href="/account/forgot-password">Forgotten your password?</a>
</div>
```

**The auth card** (`.account-form-container`, E8). 30rem (480px) as built, top-aligned by `.auth-page-main` (40px under
the top; 32px, 16px at the sides, below 641px), padded 40px (24px below 641px), and 16px between its blocks and between
the fields of its form: the card and its form are flex columns with a 16px gap, and no block carries a margin of its own.
Its heading is the page's `<h1>`, 2rem (1.5rem below 641px); until T339 it was an `<h2>`. Below 641px every `.btn` and
`.form-control` on it is 44px, an action row stacks with each button the row's width and the primary on top, the
checkbox row is 44px, its label filling the row so the whole row is the target (the box itself 20px; 6735fa98, from
the replay's A.7.12), and "Forgotten your password?" (`.account-link`) a 44px target (E7). No text sits on the auth
ground outside the card: muted words on its blue corner are 4.13:1. The MSF respondent's `--wide` card keeps its own
flow (T205): block layout, an `<h2>` a state, and its margins. `.account-purpose`, the purpose line under the lockup, and
`.account-note`, a ruled-off condition, are muted on the surface (5.09:1); `.account-email` is an email in the card's
words, breaking anywhere; `.account-steps` a numbered list of steps. The card's rules are one block of `app.css`, "T339
lane B: the auth card", with `.change-password`.

- **Sign in** (`/account/login`, static). The lockup, the purpose line, the h1, **one message slot**, the institutions'
  buttons **above** the form (Q1) with `.sso-divider` under them saying what the form is for, the form, and one link,
  "Forgotten your password?". `.sso-button` is a full-width 44px outline button, `building-2` and "Sign in with" the
  institution's configured name at its left, wrapping a long name inside it. The slot holds what sent the browser here,
  from its code (`SignInOutcome.Describe`): a **refusal**, danger, `role="alert"`; or a **notice**
  (`SignInOutcome.IsNotice`: `SessionEnded`, `PasswordChanged`, `PasswordReset`, `SignedOut`, `LockedSignedOut`), info,
  `role="status"`. **The focus rule** (C6): a refusal takes the focus itself (`tabindex="-1"` + `autofocus`), and both
  fields name it; a notice with no institution's button leaves the focus on Email, which names it; a notice beside the
  buttons takes the focus itself, so it is announced and the next Tab reaches the first institution; with nothing to
  say, Email takes the focus when there is no button, and nothing does when there are. The tab says "Error: Sign in"
  after a refusal only. **A signed-in visitor is sent Home** (E4): the notices are for someone who has just stopped
  being signed in.
- **Sign out** (`/account/logout`, and `/account/logout-confirm`, where the error page's Sign out links with no return
  address). Static, on the card: "You are signed in as …", Cancel (back to a local return address, else Home) and Sign
  out. Both GETs draw the page, each with a form and an antiforgery token of its own; the post goes to
  `/account/logout/submit` (`SignOutOutcome`; a Razor page takes GET and POST, so `/account/logout` could not be the
  post's too, B1) and requires the token (E6). A visitor who is not signed in is sent to the sign-in page with no return
  address. The shell's Sign out is one press and never comes here.
- **Link your institutional sign-in** (`/account/link-external`, static). "A Wombat account with the email … already
  exists. Enter your current password to link your institutional sign-in.", the password, Cancel and "Link and sign
  in". A refusal stands in the slot above Password, takes the focus, and Password names it; a wrong password and a
  locked account read the same (T287). When the sign-in in progress has gone, the page is **Institutional sign-in
  expired** (h1 and tab): one sentence and Back to sign in, no field and no alert.
- **Forgotten password** (`/account/forgot-password`, static for a visitor who has not signed in; T340, flow 02's option B, `round-1/Forgot-B` boards 1 and 2; until T340 Q2 A's words with no field). h1 "Reset your
  password", "Enter the email you sign in with. If it has a Wombat password, we will email it a link to choose a new
  one.", Email (`autocomplete="username"`, focused), Send reset link (`mail`) in `FormActions`, and "Back to sign in"
  (`.account-link`). Where an institution signs people in, the `.account-note` that its password is the institution's to
  reset. The form posts to `/account/forgot-password/submit` (`PasswordResetEndpoints`), which **answers every address
  alike** (T287): an account's, none's, a deactivated or an institutional one's, one past its own limit, or a fault, all
  get `Sent` in the one-time cookie with the address typed, and no answer arrives sooner than
  `PasswordResetOutcome.AnswerFloor` (500 ms) after the request began. The page then reads h1 "Check your email", an info
  notice (`role="status"`) "If an account with a Wombat password uses ‹address›, it will receive a link in the next few
  minutes. The link works once, for 60 minutes." (the address in `.account-email`), and under it, in the same notice and
  bold, "No email within a few minutes? Check the address, or ask your Wombat administrator to set a new password for
  you."; then Back to sign in (outline, `arrow-left`). **Limits** (`PasswordResetThrottle`): five requests in 15 minutes from one client address, refused in the
  slot above the form ("Too many reset links have been asked for from this network. Wait a few minutes and try
  again.", danger, focused, with `Retry-After`); three links an hour to one email address asked from one network, and
  ten an hour to it whoever asks, past either of which the answer is the same and no mail goes (T414). Until T414 the
  three counted anyone's requests, so three from a stranger held back that person's links for an hour; now the owner's
  network has a count of its own, and only a stranger asking from enough networks to spend the ten still can. Saying so
  would say whether the address had been asked about, and refusing only for an account would say which addresses have
  accounts; so the answer stays the same, and its bold second line, the administrator's reset, is the way round it. A blank address is said under the field ("Enter your email."). The mail is flow
  19's `PasswordResetEmail`, to the account's own stored address. Only an account with a Wombat password it may use, not
  deactivated, is mailed; an Administrator may reset by email too.
- **Reset password** (`/account/reset-password`, static for every visitor, `[ExcludeFromInteractiveRouting]`; T340,
  `Forgot-B` boards 3 and 3'). **The link and the cookie**, as Register's: the mail's link opens
  `/account/reset-password/start?code=…` (`PasswordResetOutcome.StartPath`, which `MailRoutes.PasswordResetStart` names),
  which keeps the code in **the reset cookie** (`PasswordResetCookie`: Data Protection, `__Host-wombat_password_reset`,
  `HttpOnly`, `SameSite=Lax`, `Secure` always, `Path=/`, 30 minutes from the link's opening) and answers 303 to the page
  with no query. The `__Host-` prefix keeps another subdomain from planting a link; like the sign-in cookie it works over
  `http://localhost` in Chrome, not in Safari. The code is Identity's own reset token with the account's id
  (`PasswordResetLink`), from its own provider (`PasswordResetTokenProvider`, a lifespan of an hour, not Identity's
  default day): a reset changes the security stamp, so a link works once, and every session of the account ends at the
  stamp validator's next look. **The form** (the link still works, asked each time the page is drawn): h1 "Choose a new
  password", "This link sets the password of the Wombat account ‹r•••@kgk.wombat.local›." (the address masked beyond its
  first character, `PasswordResetLink.Mask`, so a link someone planted in this browser shows an account that is not the
  visitor's: the start path holds any link it is sent), a hidden `Link` (the code's fingerprint, never the code), New password with `PasswordRules` (focused),
  Confirm new password, and Set password. It posts to `/account/reset-password/submit`; a refusal comes back in the
  one-time cookie and stands **in the card above its action row**, focused, as Change password's: "**Your password was not
  reset.**", the reasons, and the rules broken; the field it concerns is marked. **The card** "Reset link expired" (no
  cookie, a link expired, used, or for an account deactivated or moved to institutional sign-in since): "This link has
  expired or has already been used.", "Ask for a new link, and use it within the time its email gives.", Ask for a new
  link (primary, `mail`, to the forgotten-password page) and Back to sign in; the cookie goes. **A reset** deletes the
  cookie, signs this browser out whoever it was signed in as, and lands on the sign-in page with the notice "Your password
  was reset. Sign in with your new password." (`PasswordReset`). A failed-password lockout is cleared by the reset; a
  deactivation never is, and an account deactivated or moved to institutional sign-in within the link's hour is refused
  at the reset itself, whether or not that change moved its security stamp. The request and the reset are audited (`RequestPasswordResetCommand`,
  `ResetPasswordWithLinkCommand`) as the account, stamped with its institution, never with an address, a code or a
  password.
- **Register** (`/account/register`, static for every visitor, `[ExcludeFromInteractiveRouting]`; T373, flow 11,
  `R3-G01`–`G18`). The lockup and the purpose line head it, as sign in's (Q6). **The link and the cookie** (S1, S2): the
  invitation mail's link opens `/account/register/start?token=…` (`RegisterOutcome.StartPath`, which
  `InvitationLinks.RegistrationUrl` writes), which keeps the token in **the register cookie** (`RegisterCookie`: Data
  Protection, `HttpOnly`, `SameSite=Lax`, `Path=/account/register`, 30 minutes from when the link was opened, `Secure`
  as the request's scheme) and answers 303 to the page with no query; the page and that GET never share a route, and no
  script cleans the address bar (T315). The form posts to `/account/register/submit`, which reads the token from the
  cookie; a refusal writes its codes and the two names into the cookie (never a password) and redirects to the page with
  no query, so no address holds a name, a code or a token; success deletes the cookie. The page shows the codes once.
  **The form** (G01–G06): h1 "Complete registration"; an info notice, with no role (a standing notice, P8), "This invitation is for
  ‹address›, as ‹role and scope›." (the address in `.account-email`, `<wbr>` after its @; `InvitationScopeWords`); then
  `FormField`s: Email read-only (`readonly`, not `disabled`, no `name`), its help "The address this invitation is for. It
  cannot be changed here."; First name (`given-name`), Last name (`family-name`), with no `maxlength` (S21); the two
  `PasswordField`s with `PasswordRules`; Register in `FormActions`; and an `.account-note`, "Not expecting this
  invitation? Ignore it: its link works until ‹last day›." **The cards** (G07–G16, G18), each its own h1 and tab title,
  its sentences as plain paragraphs, no alert: "Invitation already used" and "Account already exists" (Sign in, and
  "Forgotten your password?"), "Invitation revoked", "Invitation link not recognised", "Invitation expired" ("its link
  worked until ‹last day›"), "Address not accepted", "Invitation link incomplete" (a GET with neither cookie nor token,
  S7), "Registration not completed" ("… Nothing was saved.", which F10's one transaction makes true; Try again, an
  outline link back to the page, reopens the form from the cookie), "Registered, but not signed in" (Sign in),
  "Invitation timed out" (a submit after the cookie's 30 minutes, S7), and "Another invitation opened" (build review B1:
  another invitation's link was opened in this browser after the form was shown, so nothing was registered; it names
  the address the cookie holds now, with Continue and `arrow-right`). **Signed in as someone else** (G18; Q11, M4, F5):
  a signed-in visitor gets no form, but "You are signed in as ‹name›. This invitation is for ‹address›.", "To register it,
  sign out first. Your own account is not changed.", a form posting `/account/logout/submit` with its token and a hidden
  `returnTo=/account/register` ("Sign out and continue"), and "Go to Home". The sign-out endpoint lands on Register only
  when `returnTo` is exactly that path (`SignOutOutcome.LandingFor`), never anywhere else. The submit refuses a signed-in
  caller before its own antiforgery check, back to this card, accepting nothing and replacing no session (M4).
- **Change password** (`/account/change-password`) is **static in the shell**, `[ExcludeFromInteractiveRouting]`: its
  toggles are `wombat.js`'s now, so nothing on it needs a circuit, and `/Error` shows the shell works without one. Until
  T339 it stayed interactive for its Show buttons. Its trail is Home › My account › Change password; one column,
  `.change-password`, about 640px (`40rem`); the header "Change password", "Choose a new password for signing in to
  Wombat."; a `.form-container` holding Current password, New password with **the six rules** under it
  (`PasswordRules`, `.password-rules`, which the field names with `aria-describedby`), and Confirm new password; Cancel
  (to My account) and Change password. A refusal (`ChangePasswordOutcome.Refusal`) stands **in the card above its action
  row**, focused as the page loads: "Your password was not changed." in bold, the reasons, and for broken rules the
  heading with only those rules, listed in the one order. The field it concerns is marked (`aria-invalid`, its own
  `.validation-message`: "Incorrect password.", "The password confirmation does not match.", "The new password does not
  meet the rules below.") and names its message and the refusal; while a refusal is shown New password no longer names
  the list (A15). The fields are always empty. The tab says "Error: Change password" after a refusal. With nothing to
  report nothing is focused: reaching an excluded page is a full load, so the focus is at the top of the page (never
  `FocusOnNavigate`). An account with no password of its own (`UserProfileDto.HasLocalPassword` false, read as My
  account reads it) sees, **on its first visit**, in place of the form and with no subtitle (C9), the info notice "This
  account signs in through your institution, so it has no password to change here." and Back to My account. Below 641px
  its controls are 44px and its action row stacks (E7). A change goes to `/account/profile`, with `password-updated` in
  the one-time cookie (below), where My account says "Password updated."; this page has no success state. The fifth wrong current password locks
  the account and signs the session out, to the sign-in page's `LockedSignedOut` notice (E2).
- **My account** (`/account/profile`, interactive in the shell): § My account below.
- **Verify portfolio export** (`/portfolio/verify`, static for every visitor, `[ExcludeFromInteractiveRouting]` and
  `[AllowAnonymous]`, in the shell, under the signed-out bar for a visitor who has not signed in; T379, flow 13,
  `R3-V01`–`V10`; T405, flow 20, its `R3-V01`–`V04`). The header "Verify portfolio export", "Check whether a portfolio, a
  certificate or a data-export summary was produced by Wombat, without signing in." (Q12), no trail; then `.verify-page`,
  a 44rem column 24px apart, holding the answer when there is one and then `form.form-container`, a GET form: one
  `.form-group` (the label "Content hash (SHA-256)" with its `*`, the input `.form-control.hash-value`, the refusal when
  there is one, the help `p.field-help#hash-h` and the command list `ul.cmd-list#hash-cmds`, one `code` a tool:
  certutil and Get-FileHash, shasum, sha256sum; Q6), and Verify (`shield-check`) in `.form-actions`. **The answer** (F9,
  S20) is an `ActionResult` above the form, its alerts' first sentences bold, and names the file's kind
  (`PortfolioExports.Kind`, Q8):
  - **A portfolio:** one success Alert, "**Export verified.** Wombat generated this PDF: its content is byte for byte an
    export Wombat recorded.", holding `dl.detail-list` (First generated, Exported "Once" or "3 times, the last on …",
    Trainee and First exported by as ids in `.hash-value`, Filter, File) and the ids note.
  - **A STAR's certificate in force:** one success Alert, "**Certificate verified.** … a certificate Wombat recorded.",
    then "**STAR #n is in force today.**", the list (STAR, Trainee as an id, First downloaded, Downloaded, File) and the
    ids note. A certificate whose STAR is no longer held prints no status sentence and no STAR row.
  - **A STAR's certificate no longer in force** (R3-V02, Q16): the result holds only two alerts, 12px apart: the success
    Alert (the file is genuine), then a warning Alert, "**STAR #n is no longer in force.** ‹why›", the why one of
    "Superseded by STAR #m, issued ‹date›.", "Revoked on ‹date› at HH:mm SAST." (or "Revoked."), "Its expiry date,
    ‹date›, passed." (or "Expired."), never a reason or a name. The status is the effective one on the South African day
    (an Active STAR past its expiry reads expired before the job marks it). The list and the ids note follow the result
    directly in `.verify-page`'s column, 24px apart, outside the focused region.
  - **A data-export summary** (R3-V03): one success Alert, "**Data-export summary verified.** … a data-export summary
    Wombat recorded.", the list (Request and Data subject as ids, Downloaded, or First downloaded and Downloaded when
    there were several, File "portfolio-summary.pdf, in data-export-‹…›.zip") and the ids note.
  - **Not found** (R3-V04): a danger Alert, "**No matching file found.** This hash does not correspond to any PDF
    generated by this system. One changed byte changes the whole hash: check that it was computed from the file you were
    sent."; a check that failed, a danger Alert with fixed words, the cause logged.

  Times are "yyyy-MM-dd HH:mm SAST", never UTC. The ids note, `p.verify-ids-note`, reads "People are shown by their Wombat
  user ids, never by name. The institution that issued the document can say whose they are." (M3 b), 0.875rem in
  `--muted-text` in every branch, with no margin of its own: in an alert the list's 8px margin spaces it, in the column
  the column's gap. The answer takes the focus after a press of Verify (`check=1`, `FocusOnLoad`) and leaves it alone
  from a link (`?hash=` alone, V10). **What is not a hash** is refused under the field (`.validation-message#hash-e`),
  from `VerifyExportQuery`'s typed reason (`VerifyExportRefusal`, S10): only spaces ("Enter the content hash to check."),
  a character that is no hexadecimal digit (named), the 12 digits a file's name carries, or another length. The field is
  then `aria-invalid`, keeps what was typed, names the refusal first (`aria-describedby="hash-e hash-h hash-cmds"`, N15)
  and carries `autofocus` after a press (N4), so a static page puts the focus in it with no script. The query drops every
  whitespace character and the case before it looks, so Get-FileHash's upper case and certutil's spaced form verify
  (T313); one file is one kind, the first row's. Below 641px the details list is one column, the field and Verify are
  44px and Verify is the row's width (A.7.12).

**Every field on these forms is required, and none is marked `*`** (R3-Spec; § Accessibility): a mark on each tells
nothing, `required` exposes it to assistive technology, and the browser's own check names a blank field. The fields are
`.form-group`s (`FormField`'s markup), and a password is a `PasswordField` (§ Form system). Register's fields are
`FormField`s and `PasswordField`s too (T373, flow 11).

**A refusal travels as a code, and the page chooses the words** (T265, T285). Every endpoint that sends the browser back
to an account page with a refusal sends a code, never a sentence, and never an exception's message: sign-in
(`SignInOutcome`), link account (`LinkExternalOutcome`), register (`RegisterOutcome`), change password
(`ChangePasswordOutcome`) and My account (`ProfileOutcome`), each in `Wombat.Web/Security`. The page shows the sentence it
holds for each code it knows, and one general sentence for any other. No sentence says "Please" (C5). The institutional
sign-in's refusals are `ExternalLoginRefusal` codes, which the sign-in and link pages read alike. An exception that is
not a refusal is logged, and the page says the action could not be completed. Until T285 the sign-in, link and register
pages printed their `?error=` as it arrived.

**An outcome travels in a one-time cookie, never in the address** (2026-12-01, T341). Register's codes travel in the
register cookie (T373, flow 11, S1). The other pages' outcomes (sign in, My account, change password, link, and since
T340 forgotten password and reset password), refusals, notices and statuses alike, travel in one cookie, `AccountOutcomes` (`wombat_account_outcome`; `Wombat.Web/Security`): the endpoint writes the outcome
(`AccountOutcome`: the page it is for, its codes, and for My account's Remove the provider's key and a lock's wait in
minutes) and redirects to the page's plain address. The cookie is Data Protection, `HttpOnly`, `SameSite=Lax`,
`Path=/account`, `Secure` as the request's scheme, and good for two minutes; an outcome for My account or change password
is bound to the account it was written for. `App.razor` takes it as it renders a page, once, deleting it whatever it held,
and only for the page it names; `Routes` cascades it (`AccountOutcomeNotice`), and the page takes it in
`OnInitialized`, once, so My account's circuit has it as its prerender did, and a page the circuit navigates to later is
given nothing. So the address carries nothing a page acts on: `/account/login?error=LockedSignedOut`,
`/account/profile?status=sign-in-removed&provider=…` and `?error=RemoveWrongPassword&provider=…` are the plain pages, and
**no address opens the Remove dialog**. A reload after the outcome is the plain page. Only `returnUrl` stays in the
sign-in and link pages' addresses: it is where to go next, not what happened. One cookie, not one a page: every endpoint
redirects to exactly one page, so one outcome is pending at a time. No code arrives from outside Wombat: the institutional
sign-in's refusals are `ExternalLoginHandler`'s, not the provider's. Three GETs can still leave a notice, each only when
it is true of the request: `/account/sso-challenge/{unknown}` ("That institution's sign-in is not set up", which a link
to an unknown key makes true); `/account/sso-callback` with nothing to read, which says the institution's sign-in did not
complete only when the request carried the external cookie or the remote handler's correlation state, so an attempt was
made; and `/account/session-ended`, which says the session ended only when the request carried a sign-in cookie, good
or refused. A bare GET of either of the last two reaches the plain sign-in page. Sign-out says "You have signed out."
only when it signed someone out. `Take` compares the request's `Path` without its `PathBase`, and the cookie's path is
`/account`: both assume the app is served at the site's root, as Caddy serves it today. An outcome still pending is
dropped if another `/account/*` page renders first (every one takes the cookie, and only its own page shows it), which is
accepted for a cookie that lives two minutes and holds one outcome at a time. **On Register a refusal is its field's message** (S15): AuthLayout's one message slot becomes a message per field. A
refusal sits under its field (`.validation-message`), the field marked (`aria-invalid`) and described by it, and the
focus goes to the field (`autofocus`, on a static page). PasswordRules' refusal is the Password field's message, "The
new password needs: At least 12 characters.", and the field is described by it and by the rules' list (G04). A refused
confirmation empties both password fields, keeps the focus on Password, says "The password confirmation does not
match. Type the password again in both fields." under Confirm password, and Password is described by the
confirmation's message too (G05). A name the validator refuses says so under it, "Last name: enter 100 characters or
fewer." (G06). The names are kept; the passwords never are. An invitation that cannot be used is its own card and offers
no form. Whether it can be used is the invitation preview's answer, never the code's: the preview refuses whatever no
input could put right, an invitation revoked, used, expired or unknown and an address no account can be created for
(one an account already holds, or one Identity will not take as a user name), by the provisioner's own test. So the form
never comes back under the same refusal on every submit.

**The six password rules** (C2, E11) have one heading, "The new password needs:", one order and one sentence each
(`PasswordRuleMessages`, from `WombatIdentityErrorDescriber`): at least 12 characters; at least 4 different characters;
a digit (0 to 9); an upper-case letter; a lower-case letter; a symbol, such as ! or #. `PasswordRules` lists them all
under a new-password field before anything is typed, on change password, register and the administrator's reset card; a
refusal lists only the rules broken, in the same order. The field names the list until a refusal is shown (A15); a
refusal that broke a rule marks the field (`aria-invalid`, its `.validation-message` "The new password does not meet the
rules below.", `PasswordRuleMessages.FieldMessage`), which then names its message and the refusal, not the list. The
reset card does it too (`UserDetailResetCardTests`), for a refusal that lists rules; any other refusal leaves the field
alone. The reset card has no 8-character rule: Reset password is enabled once anything is typed.

**A visitor who has not signed in gets static pages** (T181). `App.razor` gives them no render mode, so no page they
reach opens a circuit: the Blazor hub stays behind the fallback policy, because inside a circuit navigation never meets
an endpoint's policy. So everything on an `[AllowAnonymous]` page must work as plain HTML: links, form posts to a
minimal-API endpoint (as sign-in, register and link do), and `wombat.js` for any behaviour, such as the password
toggle. `@onclick`, `@bind`, `OnAfterRenderAsync` and JS interop do nothing there.

**A circuit whose account has changed is signed out within a minute** (T279). The circuit's sign-in is checked every
`SessionRevalidation.Interval` (`SessionRevalidatingAuthenticationStateProvider`); after a lock, an erasure, or a change
of roles, institution or scope, the circuit becomes anonymous and **the tab leaves it by a full page load** of
`/account/session-ended` (`SessionEnd`), never by navigation inside it (the T279 review). Two components send it, once
between them (`EndedSessionExit`, scoped to the circuit): `LeaveEndedSession`, rendered in `Routes.razor` outside the
router, the moment the sign-in ends on any page, and `RedirectToLogin` when it is rendered interactively; rendered
statically, `RedirectToLogin` still redirects to the sign-in page. The endpoint asks the account itself, whatever the
cookie's age: a session it no longer accepts, or cannot check, is signed out and sent to
`/account/login?returnUrl=…` with `SessionEnded` in the one-time cookie, which loads signed out, static, with a form and an antiforgery token of
its own, and says "Your session has ended. Sign in again." in its **info** `Alert` (`role="status"`), under the focus rule
above: Email takes the focus and names it, or, beside the institutions' buttons, the notice takes the focus itself. Until
T339 it was a danger alert, named by both fields as a refusal is. Signing in comes back to the page the tab was on. A
session the account still accepts (signed in again in another tab) goes straight back there. Until the review the
sign-in page rendered inside the old circuit, and its form posted the antiforgery token the circuit was given on its
first page, naming the old user; the cookie was refused at the post, so antiforgery refused the token and the endpoint
answered a bare 400. A form inside a circuit cannot outlive the sign-in it was rendered for, so a page must never keep a
circuit going once it is anonymous.

A fault in the minute's check (the database restarting) is logged and asked again at the next interval; only the third
in a row signs the circuit out, so a restart does not send every open tab to the sign-in page at once.

The same page is **interactive for a signed-in visitor** unless it carries `[ExcludeFromInteractiveRouting]`. So a page
that posts back to itself (`@formname` + `[SupplyParameterFromForm]`) runs two ways. Signed out, the submit is an HTTP
post that the pipeline sees. Signed in, it is an `@onsubmit` event in the circuit: there is no post, so
`[SupplyParameterFromForm]` binds nothing, the cascaded `HttpContext` is null, and no per-request middleware (a rate
limit) or response status applies to it. Such a page carries `[ExcludeFromInteractiveRouting]` as well, as `/msf/respond`
does, or it posts to an endpoint instead. **Five pages are excluded** (`App.razor`): `/msf/respond`, `/portfolio/verify`,
`/Error`, sign out and change password.

Three predated the rule and were dead signed out; none is left. The register page's `OnAfterRenderAsync`, which cleared
the invitation token from the address (T315), went with T373: the link's start path puts the token in the register
cookie and answers 303 to `/account/register`, so the token never reaches the page's address. `PasswordToggleButton`
(sign-in, register, link) was the second, until T339 replaced it with `PasswordField`, which `wombat.js` drives on a
static page. `/portfolio/verify`'s Verify button was the third. Since
T265 that page carries `[ExcludeFromInteractiveRouting]` and its form is a GET: Verify loads
`/portfolio/verify?hash=…&check=1`, and the check is made as the page renders, the same for every visitor. A check that
fails says so on the page.

**The sign-in cookie is written only in an HTTP request** (T265). A circuit's response started when the page first
loaded, so `SignInManager` there throws "Headers are read-only". Sign-in, register, link-account, sign-out, change
password, My account's name and Remove each post a form to an endpoint in `Program.cs`, which writes the cookie and
redirects. Change password's form, a plain `<form method="post" action="/account/change-password/submit">` with
`<AntiforgeryToken />`, is the browser's own post. The endpoint changes the password and issues the cookie again with the
new security stamp, in one request. A separate "refresh the cookie" endpoint would hand the new stamp to any cookie still
inside the stamp validator's interval, a stolen one included. A change redirects to `/account/profile` with
`password-updated`, a refusal back to the page with a code for each reason (`PasswordMismatch`), both in the one-time
cookie, never the words (until T339 a change came back with `?status=updated`, until T341 in the address). The page
chooses the words (`ChangePasswordOutcome`).

**My account's name is saved the same way** (2026-09-27, T335, flow 01; the review of the t335 branch). The shell names
the person from the cookie's `display_name` claim and reads no database, so a name saved in the page's circuit left the
account row on the old name, in that circuit and in the cookie, until the stamp validator next rebuilt it. The page's form,
a plain `<form method="post" action="/account/profile/submit">` with `<AntiforgeryToken />`, the two names `required` and
`maxlength="100"`, posts to an endpoint that checks the session, saves the name (`UpdateCurrentUserProfileCommand`, for
the request's caller) and issues the cookie again in one request, then redirects to the page with `saved`, or with a
code in the one-time cookie (`ProfileOutcome`: `NameMissing`, `NameTooLong`, `Failed`); the page chooses the words, takes the focus on the result
as it loads, and its title starts "Error: " after a refusal. The page loads in full, and its circuit starts from the new
cookie. `Account/ProfilePageTests` holds the page, `Hosting/ProfileFlowTests` the post, to the account row's new name.

An endpoint that issues the cookie again checks the session first (T265 review). The stamp validator looks at a cookie
once a minute (`SessionRevalidation`, T279; thirty minutes before it), so until then a session that has already ended
(an administrator's lock, a password changed in another browser, a change of roles) still reaches the endpoint. `SignInManager.ValidateSecurityStampAsync` refuses it,
and the endpoint signs it out rather than hand it the new stamp, which would keep it alive past the lock. A password
such an endpoint checks is checked as the sign-in page checks one: `CheckPasswordSignInAsync` with
`lockoutOnFailure: true`, under the sign-in throttle (`LoginRateLimitPolicy`), whose refusal goes back to the form the
post came from. An account that signs in through its institution (`AllowLocalPassword` false) has no password to
change. A fault before the change says the password could not be changed; a fault after it, in issuing the cookie,
signs the user out and says the password was changed.

#### My account (2026-09-28, T339, flow 02)

Lane C of T339's build, from the round 3 boards (`design/flows/02-sign-in-and-account/round-3/R3-MA-*`, `R3-Spec`).
`/account/profile` is interactive in the shell, and saves nothing in its circuit. Under the `PageHeader` ("My account",
"Your name, your roles, and how you sign in.") and, after change password, its `password-updated` success
("Password updated.") in an `.action-result`, the page is three cards in `.my-account-grid` (a third and two thirds; one
column to 900px), each a `section.detail-card.my-account-card` named by its `<h2>` at the h3 size, 1.1rem (§ Typography:
under the page's h1 no level is skipped), 16px between its blocks:

- **Account.** A `dl.details-list.details-list--stacked`: each term above its value, 12px between rows, the value wrapping
  anywhere (a 40-character address stays in the card); its rules are `.details-list.details-list--stacked`, two classes,
  so they outrank the base `.details-list` rules that come later in the sheet. Email, as text; Institution, by name, only for an account that
  has one (never a "none" or a dash: the platform Administrator and a College admin have no row); Roles, one per line
  (`.my-account-roles`), by label in `WombatRoles.All`'s order ("Pending trainee").
- **Your name.** The page's one form, posted to `/account/profile/submit` (§ above). The two names are `required`,
  `maxlength="100"`, and unmarked (no `*`: every field is required). Its result sits in the card above the action row,
  "Save name": "Name saved." (also for an unchanged name, E10), or a refusal. `FirstNameMissing` and `LastNameMissing`
  mark that field alone (`aria-invalid`, empty, its own `.validation-message`: "Enter your first name."), and the other
  keeps the stored name; the card says "Your name was not saved." with the same sentence. Both blank (a crafted post, or
  spaces) is `NameMissing`, and marks both. `NameTooLong` and `Failed` ("Your name could not be saved. Try again.") are
  named by both fields. **An account with an institutional sign-in** (T388, decided 2026-12-02: the institution wins)
  has no form: the sign-in writes both names at every sign-in through it, so the card shows them read-only in a stacked
  details list (First name, Last name) and under it (`#name-managed`) "Your institution manages your name: Wombat takes
  it from your ‹first sign-in's name› sign-in each time you sign in that way. To correct it, ask your institution to
  change it there."; the save refuses such an account (`NameManaged`: "Your name was not saved. It comes from your
  institutional sign-in, so your institution corrects it.", in the card).
- **How you sign in.** A `ul.signin-methods`, one `li.signin-method` a way in: its icon (`key-round`, `building-2`;
  muted, hidden below 641px), its name over what it is (`.signin-method-text`, `.signin-method-detail`), and its action.
  Password, "Your Wombat password.", with Change password, only when a password signs the account in
  (`AllowLocalPassword` and a stored password; T286). Each institutional sign-in by the provider's name, "Institutional
  sign-in." (no date: Wombat stores none, C1), with Remove (`aria-label` "Remove your … sign-in"). An account with no
  password says "You sign in through your institution. This account has no Wombat password, so there is no password to
  change here." above the list; its last way in (no password and one sign-in) has a disabled Remove described by its
  `.signin-method-reason`, "Remove: this is the only way you sign in.". Remove's results sit in the card above the list.

**Remove.** The button opens a `ConfirmDialog` in its form mode: "Remove your … sign-in?", a body that says what remains
(the password, the other institutions, or both, never "only" the password when another is linked, C5) and how to link it
again, a password field when the account has one (E3; its help "Enter your password to confirm it is you."), Cancel and a
danger "Remove sign-in". The form posts `Provider` and `Password` to `/account/external-logins/remove`
(`SignInMethodEndpoints`), which checks the session first, reads the account from the cookie, refuses the last way in,
checks the password with lockout under the sign-in throttle (the fifth wrong one changes the security stamp, so a
copied cookie ends too, and signs this browser out,
the sign-in page with `LockedSignedOut`, E2), removes the sign-in through `RemoveMyInstitutionalSignInCommand` (audited,
stamped with the institution; it checks the last way in again against the account's concurrency stamp, so two tabs
cannot remove two sign-ins past it), issues the cookie again, and redirects to `/account/profile` with, in the one-time
cookie (T341), `sign-in-removed` and the provider's key ("Kgosi Kgari Teaching Hospital sign-in removed."), or
`RemoveWrongPassword` or `RemoveTooManyAttempts`
(both shown inside the dialog, which the page opens again as it is drawn, its refusal first and focused, the field
empty; only `RemoveWrongPassword` marks the field, `aria-invalid` and "Incorrect password.": the throttle's refusal is
about the network, not the password, so the field keeps its help), `RemoveLastSignIn` or `RemoveFailed` (in the card).
The page names the institution from its own configuration, never from the address. The Remove codes and their words
live in `ProfileOutcome`, beside the name's, since both come back to this one page; R3-Spec named a separate
`ExternalLoginRemoveOutcome`, a deviation recorded here (T339 step F).

**Focus.** No result is `autofocus`ed. Once the circuit has drawn the loaded page (`OnAfterRenderAsync`), it moves the
focus once, to the one result there is: the dialog opened again, else the How you sign in card's result, the Your name
card's, or Password updated. So a result is announced once (A16). A load that fails shows `StatePanel`'s danger alert,
"Could not load your account. Nothing has changed. Try again, or come back in a few minutes.", with Try again
(`OnRetry`, B12); a retry that loads moves the focus to the Account card's heading, unless the page has a result to say,
which then takes it (one owner: the page's `FocusAfterRetry` stands aside); one that fails again, to the alert. A press
of Remove opens the dialog from `OnAfterRenderAsync`, once the render naming its sign-in is drawn: opened in the press's
own handler, `showModal` ran on the dialog as it was (no institution in its title, or the last one's; after a refusal,
the focus on the refusal the render then removed).

**ConfirmDialog's form mode** (C7). `FormAction` set, the native `<dialog class="dialog-scrim dialog-card
dialog-card--form">` holds a real `<form class="dialog-form" method="post" data-submit-once>` with `<AntiforgeryToken />`,
`HiddenFields`, the caller's `FormContent` and `.dialog-actions` (Cancel, a `type="button"` that closes the dialog, then
the `type="submit"` action). It is 28rem (448px) wide, padded 32px, 16px between its blocks; its action row has the top
rule every action row has (`.form-actions`'s: a 1px `--border-color` rule, 16px above the buttons); below 641px it pads
24px and stacks its buttons full width, the action first. An `.alert` in a My account card or in the dialog has no margin
of its own (`.my-account-card .alert`, `.dialog-form .alert`), so a result keeps the 16px rhythm. The heading and the body name and describe the dialog. On open the first
`autofocus` inside takes the focus (the caller's refusal, else its password field, else Cancel); on close, by Cancel or
Escape, `OnClosed` lets the caller put the focus back on the control that opened it. The action mode (`OnConfirm` in the
circuit) is unchanged for every other caller. **Known deviation:** R3-Spec's Cancel is a `formmethod="dialog"` submit,
which the browser closes the dialog with on its own; the build's Cancel is a `type="button"` with the circuit's `@onclick`,
so while the circuit is down Cancel does nothing, and Escape still closes the dialog (the browser's). Kept for
`OnClosed`, which puts the focus back after a dialog the page opened itself.

**44px below 641px** (E7): every `.btn` and `.form-control` under `.my-account`, and each sign-in row stacks, its action
full width. The page's classes are in one block of `app.css`, "T339 lane C: My account": `.my-account`,
`.my-account-grid`, `.my-account-column`, `.my-account-card`, `.my-account-form`, `.my-account-roles`,
`.details-list--stacked`, `.signin-methods`, `.signin-method`, `.signin-method-icon`, `.signin-method-text`,
`.signin-method-detail`, `.signin-method-action`, `.signin-method-reason`, `.dialog-card--form`, `.dialog-form`,
`.dialog-actions`. `Account/ProfilePageTests`, `Design/ConfirmDialogFormModeTests`, `Design/StatePanelRetryTests` and
`Design/MyAccountStyleTests` hold the page and its parts; `Hosting/ProfileFlowTests` and `Hosting/RemoveSignInFlowTests`
the posts.

### Anonymous static page (the MSF respondent page, T205)

A page for a stranger holding an emailed link, who never signs in: `/msf/respond`, where an MSF respondent answers. It
is the account page's shape, widened for a questionnaire, and it is the one page that is **never interactive**, signed
in or not:

```razor
@page "/msf/respond"
@attribute [AllowAnonymous]
@attribute [ExcludeFromInteractiveRouting]              @* static HTML: App.razor gives it no render mode *@
@attribute [EnableRateLimiting(MsfRespondRateLimit.PolicyName)]
@attribute [RequireAntiforgeryToken(required: false)]  @* the link is the post's authority *@
@layout Layout.AuthLayout

<PageTitle>@PageTitleText · Wombat</PageTitle>          @* one per state, its <h1>'s words; "Error: …" after a refused post *@
<div class="account-form-container account-form-container--wide respond-card">
  brand lockup (the mark at 44px), <h1> (no tabindex), the state's Alert, "You can close this page."
  … the questionnaire's state: .respond-meta, its sentence, "Who sees your feedback" (.respond-privacy, role="group") …
  <div id="msf-error" class="error-summary" tabindex="-1" autofocus>  @* only after a refused post *@
    <Alert Kind="danger" Role="alert"><strong>Your feedback was not recorded.</strong> …</Alert>
  </div>
  <form class="respond-form" method="post" @formname="…" @onsubmit="…" data-submit-once>
    … fields, only while the questionnaire is shown …
  </form>
</div>
```

- `App.razor` renders `Routes` and `HeadOutlet` with no render mode for a page marked `[ExcludeFromInteractiveRouting]`
  and for a visitor who has not signed in (T181), and `InteractiveServer` for a signed-in user's every other page. The
  attribute is what keeps the page static for a respondent who happens to be signed in. Static, the page opens no
  circuit, the link's rate limit sees the submit (an HTTP post, not a SignalR message), and it works without WebSockets
  or script. `Hosting/MsfRespondPageHostingTests` loads it signed in for that reason.
- Fields are plain inputs named `Prefix.Key[id]`, read by `[SupplyParameterFromForm]`. Give them `@onchange`/`@oninput`
  too: bUnit renders the page interactively, and the handlers are how its tests fill the form.
- The `<form>` stays in the tree when it holds nothing. Blazor answers a post whose named form is not on the page with a
  bare 400, and a link can die between loading the page and posting it.
- `data-submit-once` (`wombat.js`) drops a second submit while the first is on its way: the link takes one response.
- A refusal is the page's own state, with the status the Api would answer (`MsfResponseRefusals.Describe`), set as the
  response starts: .NET 10 writes no body for a page that ends its render at 404.
- Every state has its own `<PageTitle>`, its `<h1>` in the same words ("Feedback link expired · Wombat", "Thank you ·
  Wombat", "Feedback on Nomsa Mahlangu · Wombat"; T190), and a refused post's starts "Error:". The card's heading is the
  page's one `<h1>` in every state, with no `tabindex`: nothing moves the focus to it (T369, flow 10, T280). Each state's
  `Alert` sits under it (S9): success for Thank you, info for a link already used, warning for a closed request and an
  expired, revoked or unrecognised link, danger for the fault; every state but the questionnaire and Thank you ends "You
  can close this page.".
- The questionnaire (Q1): "{template} · Last day to respond: {date}" (`.respond-meta`; the last day on the South African
  calendar, `MsfCampaignRules.GetActiveInvitationByTokenAsync` judging "today" by `ProgrammeCalendar.DateOf`, T325), the
  sentence saying what is asked, then "Who sees your feedback" (`.respond-privacy`, `role="group"` named by its title,
  two lines with their icons) before the first question. In the form (`.respond-form`): "Questions marked * must be
  answered." when one is; each rating a `fieldset.form-group` whose legend is the question (1.1rem/600, as the comment's label, by
  `.respond-form fieldset > legend`), the required mark
  (`.required-mark`, `aria-hidden`) and a visually hidden "required", its help a `page-subtitle` naming it by
  `aria-describedby`; each point a 44px row tinted by `:has(:checked)` alone (a frame in forced colours); a comment's
  label `.respond-label`, "(optional)" when it is, its help "Up to 4,000 characters. …" (no counter: the page carries no
  script; no `maxlength`, which would cut a paste silently: a longer comment is refused, "… is longer than 4,000
  characters. Please shorten it.", build review D4); Submit feedback last. A refused post
  reloads the whole page, so its summary is an `.error-summary` that takes the focus as the page loads
  (`tabindex="-1"` + `autofocus`), and the question the refusal names points at it: the rating's
  fieldset with `aria-describedby`, a comment box with `aria-invalid`, `.input-validation-error` and
  `aria-describedby` (its help text, then the summary). Only that question.
- No antiforgery check and no token in the form: whoever holds the link can post without a browser, so the check
  protected nothing, and a browser that lost the cookie had its answers answered with a bare 400.
- The page sets `Referrer-Policy: no-referrer` (the app's own policy sent its address, token and all, as the Referer of
  every asset it loads), `X-Robots-Tag: noindex, nofollow` and `Cache-Control: no-cache, no-store`, in every state.
- Declare what the post can leave out. The form mapper sets a dictionary the post carried no key for to null, whatever
  it was initialised to: a radio group with nothing chosen posts nothing. Reset each to empty before the page reads it.
- It says what the product guarantees and no more. MSF anonymity runs one way: the respondent sees their own
  questionnaire and nothing of anyone else's answers, counts or thresholds. The comment boxes' help text says a comment
  may reach the trainee word for word, which the promise that name and email are hidden does not cover.

```css
.account-form-container--wide  /* 44rem card for a questionnaire; less padding at ≤640px */
.respond-card                  /* on the wide card: a column, 16px between blocks, the mark at 44px (T369) */
.respond-meta, .respond-privacy, .respond-privacy-title, .respond-privacy-list, .respond-form, .respond-label,
.respond-optional, .respond-required  /* the questionnaire's parts (T369, flow 10, R3-Q1) */
.error-summary                 /* a refused post's summary, focused on load; a focus ring when focused (T205) */
```

### System pages

(2026-09-27, T335, flow 01: R2-Denied-*, R2-NotFound-*, R2-Error-*; the round-2 review, S1 to S6 and D6; T321.) Access
denied, Page not found and the error page tell a person that the page they wanted is not theirs, not there, or failed,
and give them the way on. They share one shape, and none of them, nor its shell, reads the database: each is what a
person sees when something else has gone wrong. The one read on their way is the pipeline's, not theirs: the sign-in
cookie's check reads the account once the cookie is over a minute old (T279). In the error page's rerun a check that
throws draws the page signed out (below; the review of the t335 branch, 2026-09-27, T335, flow 01).

- **Signed in:** a `PageHeader` with its icon (`Icon`, `IconTone`), and one `.system-panel` under it, at most 40rem
  wide: what happened, what to do, and the way on (`.actions-cell`, the first button primary). **Signed out:** the same
  header, in a `.system-card` centred under the signed-out bar, its icon above the heading and no rule. At 390px the
  buttons stand one under another, each the panel's width and 44px tall.
- **The icon** says the kind of page: `ban` in the danger colour for a refusal, `lock` for "sign in", `search` for not
  found, `triangle-alert` in the warning colour for a failure, `info` for "nothing went wrong". It is aria-hidden: the
  heading is named by its words.
- **"Go to Home"** is the way back, everywhere (until T335 "Back to home"). The tab and the heading are the same words.
- **No page names more than the person may know.** Access denied never names the page or the roles that would open it,
  and Page not found never echoes the address (a crafted link would put its words on a Wombat page, T285's class) or
  says anything about another institution's records, which are answered 404 so as not to be known to exist.

| Page | Heading | What it says | The way on |
|---|---|---|---|
| Access denied, signed in (`/access-denied`, or in place) | You cannot open this page | "Your role (Trainee) does not open this page." or "None of your roles (Committee member, Assessor) opens this page." (`SystemPageText.Refusal`, from the claims); then "If you need it for your work, ask your institution's Wombat administrator." ("… ask the platform administrator." for an Institutional admin, a College admin or an Administrator: their institution's administrator is themselves or nobody, S1) | Go to Home |
| Access denied, signed out | Sign in to open this page | "After you sign in, Wombat brings you back to the page you asked for." when `ReturnUrl` is a path on this site (`LocalUrl`) other than `/access-denied`; else "Sign in to carry on." | Sign in: `/account/login?ReturnUrl=<it>`, or `/account/login` |
| Page not found, signed in | Page not found | "There is no page at this address." "Check the address, or start again from Home." | Go to Home |
| Page not found, signed out | Page not found | "There is no page at this address." | Go to Home |
| The error page, after a failure (500) | Something went wrong | "Wombat could not finish this request. Try again. If it keeps happening, send this reference to your institution's Wombat administrator." (signed out: "… to whoever sent you the link, or to your Wombat administrator.", since an MSF respondent has no account); the reference block | Try again (the failed address), Go to Home |
| The error page, typed as `/Error` | Nothing went wrong | "This is Wombat's error page, opened directly. No request failed, so there is nothing to report." | Go to Home |

- **Access denied is drawn in place, once** (D6, T321). A full load of a page the person may not open is sent to
  `/access-denied` by the sign-in cookie's `AccessDeniedPath`; in-app navigation to one renders `<AccessDenied />` at
  the page's own address, from `AuthorizeRouteView`'s `NotAuthorized`, which is already drawn in the default layout.
  Until T335 `Routes.razor` wrapped it in a `LayoutView` of `MainLayout` as well: two sidebars, two top rows and two Sign
  out buttons. No switch of role is offered: access is the union of the roles held, so none could open it (S1).
- **The error page** (`Pages/Error.razor`) is static (`[ExcludeFromInteractiveRouting]`) and anonymous: it renders once,
  inside the failed request, so its reference is that request's, and a visitor who has not signed in sees it, not a
  sign-in form. `Navigation/ErrorPages` wires `UseExceptionHandler("/Error")`, with a scope of its own for the rerun,
  outside Development, for a browser's page load only (a GET that accepts HTML): a failed post or `fetch` keeps its bare
  500. The handler sits **before** `SecurityHeadersMiddleware` and the 404 rerun: it clears the failed response, headers
  and all, so behind them the page lost its CSP header (`ErrorPageFlowTests` holds the nonce).
  - **The reference** is the request's W3C trace id, 32 hexadecimal characters (`Activity.TraceId`), never the
    55-character traceparent, which wrapped at 390px and which no one searches a journal for; the request's own id where
    there is no trace. `ErrorPages.ReferenceLog` logs the failure once, with the exception and that reference, before the
    page renders; the middleware's own line, which names none, is suppressed when the page answered.
  - **The reference block** (`ReferenceBlock.razor`, `dl.reference-block`): the label "Reference" and "Time" muted, the
    trace id in `--font-mono`, wrapping anywhere, and the time with its zone, "2026-09-26 15:14 SAST", on `--header-bg`.
  - **Try again** is the failed address, its path and query from `IExceptionHandlerPathFeature`, when `LocalUrl` passes
    it, and a full page load (`data-enhance-nav="false"`). With none, Go to Home is the primary button. Signed in, the
    buttons carry their icons; signed out, in both states, none, as the signed-out Page not found and Access denied
    (R2-Error-Out).
  - **In a database outage** (2026-09-27, T335, flow 01; the review of the t335 branch). The rerun runs authentication
    again, and with the database down the cookie's check throws there as it did in the failed pass. Until the review
    nothing caught the second, so a signed-in person got the server's bare 500, T321's defect.
    `ErrorPages.GuardTheSignInCheck` wraps the check (`ConfigureApplicationCookie` in `Program.cs`): in the rerun only
    (`IExceptionHandlerFeature` present), a check that throws rejects the principal, so the page is drawn signed out, and
    it signs nothing out: the cookie is left as it was, as `SessionEnd` leaves a session it could not check, and is good
    again once the account can be read. The fault is logged as a warning; the failure itself is the request's, logged
    once with its reference.
  - **Sign out is a link on the error page** (the same review). The page is drawn in the rerun, where a form's token would
    be the failed pass's, whose antiforgery cookie the handler cleared with that pass's response, so the post could be
    refused. `MainLayout` draws Sign out there as a link to `/account/logout-confirm`, which draws its own form and
    token, with the button's classes.
- **Tests:** `Navigation/SystemPagesTests` (the words from the claims, one role, several, an administrator of anything,
  none; signed out with and without a page to return to; Not found signed in and out; the error page's states, and its
  icons signed in and none signed out; Access denied in the real `Routes`, drawn once), `Navigation/MainLayoutTests`
  (Sign out a link on the error page), `Hosting/ErrorPageFlowTests` in the integration suite (the 500, the page, its
  nonce, the reference logged once, counting every error line that carries the exception; signed out; the sign-in check
  throwing in the rerun, drawn signed out with the cookie kept; no page for a post or a non-HTML request; the typed
  state), and
  `Hosting/SignInReturnAddressFlowTests` (the sign-in's return address is followed only when `LocalUrl` passes it, and
  one outside ASCII percent-encoded, at the sign-in, the institutional sign-in's callback and the link page, the raw
  `Location` held to Kestrel's rule; `ActingRoleFlowTests` the switch's, `Security/LocalUrlTests` the rule itself).

```css
.page-title-with-icon          /* the h1 with its icon: flex, centred, a 12px gap */
.page-title-icon(--warning|--danger)  /* the icon's colour: the action blue, or the kind's */
.system-panel                  /* the signed-in panel: a card, a 12px column gap, at most 40rem */
.system-card-page, .system-card  /* the signed-out card, centred 80px under the bar, 580px, --radius-xl */
.reference-block               /* dl: label | value, --header-bg, the id in --font-mono; below 641px one column, label
                                  over value, padded 0.75rem, in a panel padded 16px (R2-Error-Narrow) */
```

## Email (flow 19, T403)

Every mail Wombat sends is rendered by one shell, `EmailTemplateBase.Render` (`src/Wombat.Application/Common/Email/
Templates/EmailTemplateBase.cs`), from an `EmailDocument` (`Common/Email/EmailDocument.cs`) a template builds out of
plain text. A template writes no markup and no colour: the shell encodes every value and owns every literal. The design
is flow 19's (`design/flows/19-emails/round-3/`, Spec § 8–12), the markup each base board draws is
`design/flows/19-emails/round-3/mail-markup/R3-‹id›.html`, and `EmailShellTests` holds the shell to four of them
exactly (R3-N02, I01, A01, G02, whitespace between tags aside) and to their text twins. A mail is not a page: none of
this file's classes, tokens or components reach it, and `app.css` is never edited for a mail.

### The document

| Part | What it is |
|---|---|
| `Subject` | The subject; also the HTML's `<title>`. |
| `Preheader` | The inbox's preview line: first in the body, hidden, never in the text twin. |
| `Heading` | The one h1; never the subject repeated (T5). |
| `Greeting` | "Hi Thandi," only where a template took a first name before flow 19 (T15), and the graduation's "Dear Lerato Molefe,"; else null. Always through `EmailWords.Greeting`, which gives null for a blank name, never "Dear ," (T403 fix pass). |
| `Body`, `AfterAction` | Blocks above and below the action: `EmailParagraph` (runs: `EmailText`, `EmailNoWrap`, `EmailLink`, `EmailAddress`; a string is a text run), `EmailFacts` (`EmailFact(Label, Value)`, the shell writes the colon), `EmailList` (an optional h2, its muted rule, `EmailListItem(Name, Url, Detail)`, and what closes it), `EmailClosingLink`. |
| `Action` | At most one `EmailAction(Label, Url, OneTime)`; null on the digest and the erasure. |
| `Footer` | `EmailFooter(Why, Ask, OptOutUrl)`. |

### The shell's parts, in order (Spec § 8)

- **Document:** `<!doctype html>`, `<html lang="en" dir="ltr">`, meta charset utf-8, viewport, `<title>` = the subject,
  `color-scheme` and `supported-color-schemes` light (T14), `format-detection` off for telephone, date, address and
  email (dsN3). One `<style>`: `body{margin:0;background-color:#FFFFFF}`, `a{color:#0B5CAB}`, the 480 px query (`.w-pad`
  16 px sides, the button full width), and Outlook.com's seven overrides (below). No `a:hover` (dsN1). `body` margin 0,
  #FFFFFF, inline as well.
- **Preheader:** first in the body, a `div` with `display:none;max-height:0;overflow:hidden;font-size:1px;
  line-height:1px;color:#FFFFFF;opacity:0`, its sentence then `&zwnj;&nbsp;` × 60 (N1).
- **Frame:** the outer table (`role="presentation"`, `lang`, `dir`, `width="100%"`, `bgcolor="#FFFFFF"`, class `w-bg`),
  the Outlook ghost table of 600 in a conditional comment, the frame `width="600"` styled `width:100%;max-width:600px`
  (S1). Side padding 24 px (16 under 480 px).
- **Header:** "Wombat" as text, never a link or an image: Fraunces, Georgia, "Times New Roman", serif, 24 px, 600,
  #2C3E50, line-height 1, class `w-wm`. Then the hairline, 16 px above and 24 px below. A hairline is a bordered cell,
  `border-top:1px solid #DEE2E6;height:1px;line-height:1px;font-size:1px;mso-line-height-rule:exactly`; a spacer is a
  cell `height:Hpx;line-height:Hpx;font-size:Hpx;mso-line-height-rule:exactly` for H = 8, 16 or 24 (dsS2).
- **Content:** the h1 (24 px, 600, 1.25, #333333, margin 0) and a 16 px spacer; the greeting; paragraphs 16 px / 1.5
  #333333, `word-break:break-word`, 16 px apart; facts lines 4 px apart, the label #686F77 with its colon, the value
  #333333, a 16 px spacer after the last; a list's h2 18 px 600 / 1.3, its rule 14 px #686F77, `ul` indented 24 px, each
  `li` 16 px 8 px apart, the name the link and its detail after a `<br>` (Spec § 6), or "‹name›: ‹detail›" when the item
  has no link; a list's closing link 16 px alone in a cell padded `12px 0` (a 44 px target, dsS4), then an 8 px spacer.
- **The action:** a 44 px button cell (#2D6CDF, radius 6, padding `12px 24px`) whose whole area is the link (16 px 600
  #FFFFFF, `display:block`, `margin:-12px -24px`); no VML. Then, for an ordinary link, the link written out, 14 px
  #686F77: "If the button does not open, copy this link into your browser: ‹url›" (the URL `break-all`). For a link that
  works once (an invitation, an MSF request, the reset: `OneTime`), the copy box instead: "Or copy your link into your
  browser:" (14 px #333333), then the URL in a box with a 1 px #7B848D edge, radius 6, padded `10px 12px`, in Consolas,
  "Courier New", monospace, 14 px, `break-all`, and a 16 px spacer.
- **Footer:** a cell padded `8px 24px 32px 24px` (24 px above the hairline with the content's last margin), the
  hairline, a 16 px spacer, then 14 px #686F77 paragraphs 8 px apart: the why sentence (one, always); the ask line, in
  words ("Questions about this invitation: ask Nolwazi Mbatha."), only where someone can be named; on a periodic mail
  the opt-out, "On [My data rights], under Reminder emails, tick “Stop the regular reminder emails” and press Save. That
  also stops the other regular reminder emails." (curly quotes); and last on every mail "Replies to this address are not
  read." No unsubscribe link and no `List-Unsubscribe` header (Q11, later); no Reply-To (Q3).

### Colours (Spec § 9)

Eight literals, each a token's value, in `EmailPalette`; `EmailPaletteTokensTests` holds each equal to `app.css`'s
`:root` and the pairs at their ratios. **Every colour is inline on its element, and its class repeats it** in the
overrides, so a client that strips `<style>` loses nothing (R3-X03, X04).

| Literal | Token | Where | On #FFFFFF |
|---|---|---|---|
| #333333 | `--text-color` | body, h1, h2, values, the copy box's lead | 12.63:1 |
| #686F77 | `--muted-text` | footer, fact labels, a list's rule, the written-out link's lead | 5.09:1 |
| #0B5CAB | `--link-color` | every link | 6.70:1 |
| #FFFFFF | `--on-fill`, `--surface-color` | the ground, the copy box, the preheader; the button's label (4.86:1 on #2D6CDF) | — |
| #2D6CDF | `--secondary-color` | the button cell | 4.86:1 |
| #2C3E50 | `--primary-color` | the wordmark | 10.98:1 |
| #7B848D | `--input-border` | the copy box's edge, never text | 3.80:1 |
| #DEE2E6 | `--border-color` | hairlines only | 1.30:1 |

**Dark mode** (dsS3, kept by the operator): the metas say light, and the `<style>` carries Outlook.com's overrides, each
repeating an inline value: `[data-ogsb] .w-bg`, `[data-ogsc] .w-t`, `.w-m`, `.w-a`, `.w-wm`, `[data-ogsb] .w-btn`,
`[data-ogsc] .w-btn-a`. A client that inverts the whole mail keeps every pair legible (Spec § 9 "Inverted": 13.08:1
body, 6.68:1 footer, 10.07:1 links, 7.74:1 the button). A client that recolours only part of it is the known risk,
inferred: a dark label on the kept #2D6CDF reads at 3.31:1, #333333 on #121212 at 1.48:1, links at 2.80:1. No board or
test can settle what a given client does; the overrides are why the risk is a partial recolour and not the default.

### Type (Spec § 10)

- Body: `'Source Sans 3','Segoe UI',system-ui,-apple-system,Roboto,Helvetica,Arial,sans-serif` on every text element
  (Q4); the word Wombat alone in Fraunces, Georgia, "Times New Roman", serif; the copy box in Consolas, "Courier New",
  monospace. **None is loaded**: no `@font-face`, no `<link>`.
- Sizes: 24 px the wordmark and the h1; 18 px the h2; 16 px the body, lists, facts, the button and the closing links;
  14 px the footer, a list's rule, the written-out link and its lead, the copy box and its lead; 1 px the preheader and
  the hairline cell.

### Words (Q5, K19, T101)

- **A day ISO, a time HH:mm SAST, both unbreakable.** `EmailWords.Day` "2026-11-12", `Time` "05:05 SAST" (UTC+2, no
  daylight saving), `DayAtTime` "2026-11-12 at 05:05 SAST", the day by `ProgrammeCalendar.DateOf` (22:30 UTC is
  "2026-11-13 at 00:30 SAST"); `EmailTimeAgreesTests` holds them to the pages' `SastTime`. The shell keeps every
  "YYYY-MM-DD", "YYYY-MM-DD at HH:mm SAST" and "HH:mm SAST" it finds, in any value (the preheader, a heading, a list
  item, a fact), in one `white-space:nowrap` span; `EmailNoWrap` does it for any other words. Never `DateTime.Now`,
  `ToLocalTime()` or a hand-written offset.
- Counts by `EmailWords.Count` and `Days` ("1 day", never "1 days"); a list of moves by `OrList` ("Complete or
  Decline"); an EPA by `Epa` ("PAED-001 — title"); a person by `Name` ("First Last"), no title, no pronoun.
- An address in running text is `EmailAddress`, which may break anywhere (X01); a long name breaks at a word.
- **No free text written about a person** in the subject, the preheader, either body or a log line (T101, D58): no note,
  reason, rationale, condition, decision note or form answer. A mail says what happened, when and by whom, and links to
  where it can be read. `MailAssert.HoldsNone` asserts it.
- **Links** are absolute on `Wombat:BaseUrl` through `MailRoutes.Absolute` (`AccountNotices.LinkTo` calls it), each a
  page's `@page` (`MailRoutesTests`). A one-time link only in its own recipient's mail.

### The text twin (Spec § 8 "Text twin", S11, N5)

The h1; then each block, one blank line between blocks: the greeting; each paragraph, an inline link's URL on its own
line after it; a list's h2, its rule and its items with no blank line between them, each item "  - ‹name›: ‹detail›" and
its URL on the next line indented four spaces; facts lines with no blank line between them; the action as "‹Label›:"
with its URL on its own line; a closing link the same way; the after-action paragraphs. Then `--` (no trailing space)
and each footer sentence a paragraph, the opt-out's URL on its own line. No "Wombat" line, no preheader, no hand
wrapping, `\n` line ends. `MailAssert.TwinsAgree` holds the twin to the HTML's every sentence and link, in order.

### What the build settled beyond the boards (T403's lanes and fix pass)

The boards draw each mail with a cast member's values; the build words the cases no board draws. Each sentence is a row
of `design/flows/19-emails/build-contracts.md` § 6.
- **Nobody to name.** A person the directory has no name for is never their user id. A mover or a reminder's sender is
  "Someone" (`EmailWords.Unnamed`; `ReminderSenderName`), and that mail then has no "Questions about it: ask …" line. A
  chair, a trainee, a resolver, a reviser or a campaign's coordinator with no name is "The chair", "A trainee", "The
  appeal body", no reviser clause, "A coordinator" (K15). A greeting with no name is no greeting
  (`EmailWords.Greeting`).
- **Counts and parts.** One STAR is "1 STAR" and its singular forms; one move "Your move on it: ‹X›."; an activity with
  no EPA drops " · ‹EPA›" from its subject and its facts; no declared date drops the date (M2); a STAR with no level
  label drops "at level ‹n›" and the Level line; under a day is "less than a day"; a nudge setting below a day "some
  time".
- **"a" or "an"** before a type's name by its sound: an initialism by its first letter's name ("an MRI review", "a
  DOPS"), a word by its first letter (`ActivityMovedEmail.Article`).
- **Apostrophes are curly in a mail** ("review’s", "learners’"), as the boards draw them; a page's shared words keep
  their straight ones (`CommitteeDecisionWording.Replaces`).
- **A closing link with words around it** ("and 30 more on Programme trainees.") keeps the 44 px cell: the link is the
  label alone, and `EmailClosingLink`'s `Lead` and `Tail` stand beside it in the cell (R3-G03).
- **Numbers from their rule, never a literal.** The digest's 30 days is `FilingMoments.WindowDays`; the expiry notice's
  30 and 7 are `ExpiryNotices`; the draft reminder's 14 `ReminderCadence.DraftUntouchedDays`; the assessor nudge's days
  its setting. So a mail cannot name a day its job does not use.
- **Every sender's link is a `MailRoutes` member** (Login, DataRights, MyAuthorisations, …), never a route literal.
- **What a page quotes of a mail is the mail's own.** Send a reminder's dialog quotes the reminder's subject with the
  sender named by the page's query (`WaitingForAssessorsDto.SenderName`, the mail's rule) and the item by the mail's
  `AssessorPendingNudgeEmail.ItemName`, as the Sent result does; My data rights' Reminder emails help names every kind
  of one-off mail, a STAR revoked, about to expire or expired among them (P1).
- **Where a link lands.** A ratification's link opens the review for a former trainee too (`TraineeOrFormerTrainee`,
  Q18; their menu offers My committee reviews, B1); a Ratified review offers the lodge block only to a holder of the
  Trainee role, and reads "Only a registrar in training can lodge an appeal." to anyone else (B2), since the lodge's
  handler demands Trainee.
- **Logs.** A mail that cannot be sent is an Error line naming the recipient's user id and the job or the review, never
  an address, a reason or a note; a job's run line ends " Sends failed ‹n›." A lodged appeal nobody may hear is one
  Information line by the review's id.

### Never in a mail (S3, S4)

No `<img>` (Q2: no image, so images off changes nothing), no loaded font, no `<link>`, no `<script>`, no tracking, no
`href="#"`, no margin on a table, no colour but the eight, no colour only in `<style>`. `MailAssert.Shell` checks each.

### Tests

`Application.Tests/Email/EmailShellTests` (the four boards' markup and twins, the preheader's pairs, the wrap rules,
the encoding, the unbreakable days), `EmailWordsTests`; `Web.Tests/Email/EmailPaletteTokensTests`, `MailRoutesTests`,
`EmailTimeAgreesTests`. `tests/Shared/MailAssert.cs` (`Shell`, `TwinsAgree`, `LinksAbsolute`, `HoldsNone`,
`WithoutStyle`, `Preheader`) is linked into the Application, Infrastructure, Integration and Web suites, and every
template's test calls it.

## PDF (flow 20, T405)

Every PDF Wombat produces (the portfolio, the data-export summary inside an access or export download, and a STAR's
certificate) is drawn by QuestPDF under `src/Wombat.Infrastructure/Reporting/`, rendered only through
`QuestPdfRenderer` (T200; `PdfRenderingTests`). The design is flow 20's (`design/flows/20-pdfs/round-3/project/`, the
Spec boards `R3-0-spec` to `-spec-4`; each board's text in `round-3/boards-text.md`). `f20r3.css`'s `.pdf-*` rules are
the document's numbers in pt; its `.cv-*` rules are the canvas's and never ship. A PDF is not a page: none of this
file's classes reach it, and `app.css` is never edited for a PDF. Section 0 (`design/flows/20-pdfs/build-s0-notes.md`)
built the frame and the shared names below; each section's body is its lane's.

### The faces

| File (`Reporting/Fonts/`, shipped beside the application) | Family registered | Source |
|---|---|---|
| `SourceSans3-Regular.ttf`, `-Semibold.ttf`, `-Bold.ttf` | `Source Sans 3` | Adobe's release 3.052R, `TTF-source-sans-3.052R.zip`, unchanged |
| `SourceCodePro-Regular.ttf` | `Source Code Pro` | `adobe-fonts/source-code-pro`, branch `release`, `TTF/`, unchanged |
| `Fraunces-SemiBold-opsz9.ttf` | `Fraunces` | cut from `wwwroot/fonts/fraunces-var.woff2` by `design/tools/fraunces_pdf_instance.py` (wght 600, opsz 9, SOFT 0, WONK 1; WONK's always-on glyphs folded into the cmap so the text layer reads them) |

Each beside its OFL text (`OFL-SourceSans3.txt`, `OFL-SourceCodePro.txt`, `OFL-Fraunces.txt`; the Fraunces instance
is a Modified Version and stays under the OFL, `NOTICE-Fraunces-SemiBold-opsz9.txt`). Per W-011 the faces are files
beside the application, never compiled into it: `Content` of `Wombat.Infrastructure`, copied to `Reporting/Fonts/` in
the build and `dotnet publish` output, read from `AppContext.BaseDirectory`; a missing face or licence stops startup
with a `FileNotFoundException` naming it. The mark is Wombat's own and stays an embedded resource,
`Reporting/Brand/wombat-mark.svg`, a copy of `wwwroot/brand/wombat-mark.svg`. `PdfFonts.EnsureRegistered()` registers
the five once per process (`FontManager.RegisterFontFromStream`), each under the family its file declares, checks that
every family arrived, and sets `QuestPDF.Settings.UseSystemFonts = false`: no glyph is ever drawn from a host font. Adobe's static files are
shipped, not an instance of the site's variable Source Sans 3, because its licence reserves the name "Source": an
instance would be a Modified Version that may not carry it. Italic is not embedded (dsN1). `PdfFontsTests` pins every
file's SHA-256.

### Determinism

- The same data on the same day gives the same bytes (T078, A1): no component reads a clock. The record day is the
  command's (`PortfolioExportRequest.RecordDay`, `EntrustmentCertificateRequest.Today`), the South African day the export
  or download ran (`ProgrammeCalendar.DateOf`). Nothing under `Reporting/` names `DateTime.Now`, `UtcNow` or a
  `TimeProvider`.
- The metadata is `PdfMetadata.For(title, subject)`: Author, Creator and Producer "Wombat", `Language = "en-ZA"`, the fixed
  2000-01-01 dates. Titles (T21): "‹name› · Portfolio · ‹institution›", "‹name› · Portfolio · data export ·
  ‹institution›", "‹name› · STAR #n · ‹EPA› at level ‹l›". Every PDF claims PDF/UA-1 (`PdfMetadata.Settings`, T406);
  the random id QuestPDF writes with it is replaced by one derived from the content (`PdfIdentifier`), so the claim
  keeps the same bytes (QuestPDF 2026.9.2 still writes a random one). QuestPDF 2026.2.4's tagged writer corrupted its
  output when a garbage collection ran mid-render; 2026.9.2 does not (T415, measured: `PdfUnderCollectionTests`), so
  `QuestPdfRenderer` does nothing about collection.
- Every list is ordered in memory with `ReportOrder.Text` (case-insensitive ordinal, then ordinal), ties by id (cdS5);
  never the database's or the culture's collation.
- Same bytes is required per host, not across hosts (P1): Windows (DirectWrite) and Linux (FreeType) give different
  bytes for the same document, each stable; a file is checked against the hashes its own host recorded.

### Colour and type

- `PdfPalette`: ten of `app.css`'s tokens as hex: `Text`, `Muted`, `Primary`, `Success`, `Warning`, `Danger`,
  `InputBorder`, `Hairline` (`--border-color`, the running header's and footer's 0.75 pt rules only), `HeaderBand`,
  `Surface`. **Every colour goes through `PdfPalette`**; `PdfPaletteTests` holds each to its token, every pair of Spec-2
  § 8 to its contrast in colour and in grey, and fails on a `Colors.*` or hex literal anywhere else under `Reporting/`.
- `PdfType`, Spec-2 § 7's ladder (size / leading pt, weight, colour): `Body` 10/14; `Small` 9/12; `SmallMuted`; `Label`
  9/12 600; `Footer` 9/11 muted; `FooterAddress` 9/11 text; `Mono` 9/12 Source Code Pro; `Issuer` 14/18 600 primary;
  `Eyebrow` 9/12 600 muted 0.08 em (upper-cased in code, invariant culture); `TitleName` 26/31 700 primary;
  `ProgrammeLine` 11/15; `ProgrammeSentence` 12/16; `H2` 14/18 700 primary; `H3` 11/14 700; `H4` 10/14 700; `CertTitle`
  20/24 700 primary; `CertStar` 10/14 muted; `StatusWord(colour)` 14/18 700 and `StatusWordRest(colour)` 400; `Statement`
  11/15; `Wordmark` Fraunces 9/10 600 primary.
- `PdfSpace`: 3, 6, 12, 18, 24, 36 pt (the `--space-*` scale at 12 pt); the print-only 1.5 and 4.5 pt, the box padding
  9 × 12 pt, and the columns 15, 24, 33, 96, 128, 132 pt (dsN3). Source Sans 3's default digits are tabular (every
  digit's advance is equal in all three weights; measured), so a right-aligned figure column needs no feature.

### The primitives (`PdfParts`)

| Primitive | What it draws |
|---|---|
| `SectionHeading(name, heading, lead, content)` | The section's anchor (the contents' `SectionLink` and `BeginPageNumberOfSection`), its h2 "n · Heading" and lead on its first page, "‹heading› (continued)" atop every later page (`Decoration.Before`, `ShowOnce` / `SkipOnce`); a section with an empty body still prints its heading (a zero-height first item: QuestPDF drops a decoration over an empty column). **The heading never ends a page alone** (render sweep): the section starts with `EnsureSpace` of an upper bound of its h2 and lead plus 36 pt of body (three 9/12 lines), so it moves whole when only its heading would print; no section adds an `EnsureSpace` of its own. Its content spans the column's width. |
| `TableHeaderCell`, `TableCell` | SemiBold on `HeaderBand` over a 1 pt `Text` rule; body 9/12 over a 0.5 pt `InputBorder` rule; cells 3 / 4.5 pt; body cells kept whole. The header row repeats by itself. |
| `KeptRow(columnCount, columns, cells)` | One table row kept whole (render sweep): a cell spanning the table's columns, kept whole, holding the row as a one-row table of the same columns. QuestPDF keeps cells, not rows, and draws a row when any cell partly fits, so a row of whole cells still split between them. Section 1's two tables, section 3's and the trail's rows use it; the trail's last row is the same form, holding the last four rows and the end box (cdS8). |
| `KeptWhole` | `PreventPageBreak`: moves to the next page when it does not fit, splits only when taller than a page. `ShowEntire` throws there, and QuestPDF has no keep-with-next. |
| `Card`, `CardPart` | 12 pt apart, 1 pt `InputBorder`, radius 4, padding 9 × 12, kept whole; a part 9 pt below the one before it, over a 0.5 pt rule, 6 pt under it. |
| `Box` | 1 pt `InputBorder`, radius 4, padding 9 × 12 (the request box, "Checking this file"). |
| `FieldTable(labelWidth, rows)` | The certificate's field table: a muted label column, 10/14 values, 4.5 pt rows over 0.5 pt rules. |
| `LevelKey(scale, only)` | "Levels (‹scale›)" 4.5 pt under its table, one row per level, highest first: the label SemiBold `Text` in 15 pt, the description muted. One key per scale a section prints (Q23). |

### Tagging (PDF/UA-1, T406, T415)

Every PDF is tagged, and a new part is tagged as it is drawn. Two checks: `PdfTextLayer.PdfUaFaults` (Infrastructure
tests, always run) reads the file for the faults a build can introduce, and `VeraPdfTests` runs veraPDF's PDF/UA-1
profile (`--flavour ua1`) over `PdfCorpus` (the portfolio empty, Dr Molefe's record and a 600-move trail; the summary
empty and over the record; the certificate in six states) when `WOMBAT_VERAPDF` names the launcher (skipped otherwise).
On QuestPDF 2026.9.2 every file passes all 106 of veraPDF 1.30.4's ua1 rules (2026-12-02). veraPDF checks only the
machine-checkable half of PDF/UA (the Matterhorn Protocol's human checks, such as whether alternative text and reading
order make sense, are not automated): the claim rests on both. `PdfUnderCollectionTests` (`WOMBAT_PDF_GC_STRESS` = renders
per document) renders the corpus while a thread forces collections and requires every file readable, fault-free and
byte-identical.

- **Headings** carry their level (`SemanticHeading1` to `SemanticHeading5`), set by the outline, not the style: the name
  (portfolio) or the title (certificate) is the one H1; "Contents", "Checking this file" and each section's
  "n · Heading" are H2; under a section, H3 (an instrument, a STARs table's heading, a review, a campaign, the end box),
  then H4, then H5 (an activity's card is an H4 under its instrument though set as an h3; its form sections H5). No
  level is skipped. The certificate's "What this statement says" is an H2 though set as an h3.
- **A section** is a `Sect` (`SectionHeading`); **the contents** a TOC whose entries are links saying where they go
  ("Go to section 1, Statements of Awarded Responsibility (STARs)").
- **A table** is `SemanticTable()`; its header cells are `TableHeaderCell` (TH); a field table's and the title page's
  facts' labels are row headers. A `KeptRow` is a TD spanning the columns holding a one-row table of the row's cells
  (QuestPDF has no row kept whole that could stay the outer table's cells).
- **Artifacts** (`SemanticIgnore()`), so a screen reader meets them never or once: the running header, the portfolio's
  footer, the mark and "Wombat", every "(continued)" repeat. The certificate's footer is read (tagged) at the page's end:
  for an Active STAR it is the one place the certificate names the Verify page.
- **A no-break space** is drawn as the space glyph inside a `/Span` whose `/ActualText` is U+00A0 (QuestPDF 2026.9):
  the text layer reads U+00A0, and the span, inside its tagged sequence, needs no MCID of its own.
- Borders, backgrounds and rules are artifacts by themselves (QuestPDF). An image needs `SemanticImage(alt)` or
  `SemanticIgnore()`: untagged, it is content outside the tree, a PDF/UA fault.

### The frame

- **Portfolio and summary:** A4, 43 pt margins every side (cdN5), the `Surface` sheet.
- **Page 1, the title page** (`TitlePageComponent`): the issuer (the preferred profile's institution; none with no
  programme, T27), 36 pt, the eyebrow "PORTFOLIO" or "PORTFOLIO · DATA EXPORT", the name (an unbroken word wraps), the
  programme line, 18 pt, the programme sentence (running, completed, withdrawn, none: Spec-3 § 9), the summary's request
  box (cdS4), 18 pt, the facts from "Record as on" (132 pt muted labels), 24 pt, "Contents" (number 15 pt, title and
  count muted, page 24 pt right-aligned, each a link to its section), then "Checking this file" at the body's foot, kept
  whole: when it cannot fit, it moves whole to the top of page 2 and section 1 begins under it (dsS1, a dynamic
  component). Page 1 has no running header (`Header().SkipOnce()`).
- **The running header** (`RunningHeaderComponent`), from page 2: the name 600 in `Text`, then " · Portfolio[ · data
  export] · ‹institution›" muted, the period at the right ("Activities ‹from› to ‹to›", one end alone, or "Every activity
  on record"), which never wraps; over a 0.75 pt hairline, 12 pt above the body.
- **The footer** (`PdfFooterComponent`), every page: "Page n of m · Check this file at ‹base URL›/portfolio/verify with
  its SHA-256", 9/11 muted with the address in `Text`, 9 pt under the body over a 0.75 pt hairline; the mark (10 × 10
  pt) and "Wombat" at the right. A long base URL wraps the left part to two lines, only before "Check" or after a "/"
  (cdN9: the text engine's line-break rules). An empty `Wombat:BaseUrl` prints "Wombat’s Verify portfolio export page
  (/portfolio/verify)" (T22).
- **The certificate** (`CertificateFrame`): A4, 45 pt top and bottom, 50 pt at the sides, no running header, the same
  footer ("Page 1 of 1").
- **The sections**, in their order (T1), 24 pt apart (the content column's spacing, not a padding, so a section that runs
  on or moves starts its later pages where section 1 starts), every one printed whatever it holds (T19): 1 STARs, 2 committee
  decisions, 3 progress per EPA, 4 activities, 5 Multi-Source Feedback, 6 audit trail. Each component exposes `Number`,
  `Name` (the anchor), `Heading`, `ContentsTitle`, `ContentsCount(data, frame)` and `Compose(container, data, frame)`;
  its data is its own record (`Reporting/Sections/`) loaded by its own partial (`PortfolioPdfService.‹Section›.cs`).

### Recording

Every PDF is recorded in `PortfolioExports` by its SHA-256 with its kind (`ProducedDocumentKind`: Portfolio 1,
StarCertificate 2, DataExportSummary 3; migration `T405_ProducedDocumentKind`, rows before it are portfolios), a
certificate's STAR (`EntrustmentDecisionId`), a summary's request (`DataRightsRequestId`) and zip (`ArchiveFileName`).
Verify reads it by `(ContentHash, Kind)`. The rows are written after their render, by the command, never by a builder:
the export and the certificate's download write theirs; the data-export download (`AccessExportResult` carries the
summary's hash and moment) writes the summary's only when a summary PDF was made, `ExportedByUserId` the downloader (an
Administrator may download), `TraineeUserId` the data subject. A summary that fails to render is logged by the request
id and the exception's type only (never its message, which can carry a name), and the zip holds `data-export.json`
alone. The JSON's `kind` values are the enum's names (access report schema v3).

### Where the build departs from the boards

What is built, where it differs from flow 20's round-3 boards (`design/flows/20-pdfs/build-lane-{a,b,c,d}-notes.md`,
`build-s0-notes.md` § 5, `sweep.md` § 2):

- **The title page** replaces the old summary page: the per-type counts ("N total, M complete", "MSF reports: n") print
  nowhere; the data stays. The eyebrow is upper-cased in code (dsS6). The programme line names the curriculum with its
  version, "Paediatric EPA Curriculum (11.1)", and the College fact its short code, "(CPSA)".
- **Section 1** prints "In force on ‹day› (0)" with no table when none is in force; a STAR superseded with no expiry, or
  whose successor came after its last day, reads "Issued ‹date› at review #n." with no expiry clause; one whose successor
  is not held, "Superseded." with Since "—".
- **Section 2** orders reviews newest first by scheduled day, then ratification moment, then id. "(chair)" follows a
  ratifier's or resolver's name only when they sat as chair of that decision. A dismissed appeal prints no moment and no
  resolver ("Dismissed: the decision stands."), a remitted one both, as the boards draw.
- **Section 3** keys the latest ratings too, not only the minimums; a rating off the item's ladder is not keyed. An ended
  programme's last period reads "‹n› of ‹m› so far". Its sentences use the typographic apostrophe.
- **Section 4**: an instrument's heading and its first card are `ShowEntire` (a true wrap moves the group, decoration and
  all; `PreventPageBreak` left the heading at the foot), except a first card whose upper-bound height passes 540 pt,
  which is `PreventPageBreak` and may leave its heading at a foot. An EPA field prints "PAED-012 · ‹title›". The MSF
  record's "section 5, page ‹p›" is formatted explicitly (`Format`): a forward section-page number with QuestPDF's
  default placeholder broke the layout. **A group is an activity type, never a name** (T423, CR-3;
  `PortfolioTypeGroups`): keyed by the type's id, so one type's activities pinned to different versions stay one group,
  and two types sharing a name (an institution's and the College's, which the builder's name rule cannot see across)
  are two. The heading prints the type's name; where another group of the file shares it (trimmed, case folded), each
  says whose it is in the activity-type list's Set by words, "Mini-CEX, set by CPSA · 2", "Mini-CEX, set by Kgosi Kgari
  Teaching Hospital · 1", "…, set by the platform"; where the owner does not tell them apart, the discipline too, "…, set
  by CPSA for Paediatrics / Neonatology"; any still alike, "(1 of 2)" in id order. A name no other group shares prints
  plain. Groups by heading (`ReportOrder`), then id.
- **Section 5** prints no lead when no report is released (R3-D05, U04). Its groups keep the aggregation's order
  (Consultant before Nurse), every average "of 5". Learner feedback is labelled "Learner feedback" under the campaign and
  "Teaching contexts" (the longer label wrapped in the 96 pt column); its rules are 0.5 pt `InputBorder`, not the
  hairline.
- **Section 6**: the # column is 27 pt and From 54 pt (R3-P10 draws 18 and 48, which broke "100" and "Requested"). With
  no move it says "No activity is in this file, so no move is listed."
- **The certificate**: the curriculum is one that lists the STAR's EPA, the trainee's own first, in force on the issue
  day when one is, else any (lowest id); the issuer is the panel's, never the profile's (T310). "Ratified … by ‹name›
  (chair)" names the review's ratifier, else the issuing chair; with no ratification the row is "Chair · ‹name›". The
  checking line sits at the body's foot (`ExtendVertical().AlignBottom()`), at least 12 pt under the fields. The
  campaign line drops "Multi-source feedback." (R3-C07); learner feedback keeps its kind first. `.pdf-nb` is not built
  (QuestPDF has no no-wrap span; no board's value wraps there).
- **Faces**: registered under their files' own typographic family (QuestPDF 2026.9 dropped custom names, T415): the three
  static weights are one family "Source Sans 3", and the Fraunces instance is "Fraunces"; registration throws if either
  name does not arrive.

## app.css section order

`app.css` is one file, but it has mandatory sections and section headers. Keep them in this order so two sessions don't re-sort and conflict.

```css
/* ── Fonts ─────────────────────────────────────────── */
@font-face (Source Sans 3 upright and italic, Fraunces)

/* ── Design tokens ─────────────────────────────────── */
:root { … }

body, button/input/select/textarea (font: inherit), .auth-page-shell, .auth-page-main (top-aligned; T339), a, a:where(:hover), main

/* ── Base ──────────────────────────────────────────── */
h1..h5, .page-subtitle

/* ── Header + search ──────────────────────────────── */
.header-container (actions on the heading's baseline; ≥1024px: nowrap, the title block flex 1 1 20rem, the actions flex none, T394 Q20), .header-container h1 (no margin), .page-title-with-icon, .page-title-icon(--warning|--danger), .search-container, .search-input, .search-grid, .search-field, .search-hint

/* ── Tables ────────────────────────────────────────── */
.table-container, .clinic-table, .clinic-table tr.is-editing, .clinic-table--compact, .col-wrap, .col-fit, .col-actions, .clinic-table--inputs (+ @container inputs-grid), .actions-cell

/* ── Buttons ───────────────────────────────────────── */
.btn, :focus-visible (every element's ring), h1[tabindex="-1"]:focus, .btn-{variant}, .btn-outline, .btn-sm, .btn-xs

/* ── Forms ─────────────────────────────────────────── */
.form-container, .form-grid, .form-group (+ > p, > .btn), dl.form-group (+ > dd), .full-width, .form-control, .form-select, .form-select-sm, .form-check, .check-grid, .scale-choices, .form-actions,
  "T339 lane B: the auth card": .account-form-container(--wide), .account-purpose, .account-email, .account-link, .account-steps, .account-note, .account-brand(-mark|-text), .change-password (+ ≤640px: 44px controls, stacked action rows),
  "T339 lane C: My account": .my-account…, .details-list--stacked, .signin-method…, .dialog-card--form, .dialog-form, .dialog-actions

/* ── SSO ──────────────────────────────────────────── */
"T339 lane B: the institutions' buttons": .sso-divider, .sso-providers, .sso-button

/* ── Alerts ────────────────────────────────────────── */
.alert, .alert-{kind}, .alert-row, .alert-row-text, .error-summary

/* ── Validation ────────────────────────────────────── */
.validation-message, .validation-summary-errors, .input-validation-error (+ .invalid, [aria-invalid="true"], forced colours), .field-warning

/* ── Cards ─────────────────────────────────────────── */
.detail-card, .detail-card--{variant},
  "Flow 03: Log an activity and the form (T342)": .form-column, .activity-form, .form-section(-head|-owner|-empty), .form-section--locked, .form-section-lockhead, .form-section-lockbody, .field-help, .field-readback, .required-mark, .form-readout-value, .rung-row, .rung(--pending|.is-chosen), .rung-check, .rung-descriptor, .refusal-summary-list, .submit-check, .form-actions--moves (+ .btn-quiet--danger), .btn-quiet(--danger), .btn.is-unavailable, .btn[aria-disabled="true"].is-running, .move-reasons, .instrument-group(-head), .instrument-picker, .instrument-link (+ ≤640px: one card deep, 44px controls, the bar stacked)

/* ── Dashboard grid ───────────────────────────────── */
.dashboard-grid (+ > *, three/two/one tracks), .dashboard-span-{N}, .dashboard-card-title, .dashboard-card-skeleton, .list-row, .home-action (≤640px)

/* ── Details grid ─────────────────────────────────── */
.details-grid (+ responsive),
  "Flow 03: the activity page (T342)": .activity-status(--others|--done|--declined), .activity-status-main, -label, -head, -headline, -body, -meta, -quote, -action, .activity-card-title, .activity-grid, .activity-about (+ .field-warning), .activity-sections, .activity-moves, .note-panel(-title) (+ .validation-summary-errors), .history-table .has-note, .history-note, .history-late, .history-details, .history-list, .history-row, .history-meta, .history-zone (+ ≤640px, scoped to .activity-page)

/* ── System pages ─────────────────────────────────── */
.system-panel, .system-card-page, .system-card, .reference-block (+ ≤640px),
  "Flow 03: My activities and Needs you (T342)": .list-section, .list-section-title, .needs-you-rule, .needs-you, .needs-you-row, .needs-you-why, .activity-link, .activity-link-to, .clinic-table--stack (≤640px),
  "Flow 04: the waiting row (T350)": .needs-you-row--overdue, .needs-you-row .activity-link (wraps), .needs-you-badges, .badge-overdue,
  "Flow 04: the Assessor's Home and the inbox (T350)": .card-empty, .waiting-more, .decided-list, .decided-row, .decided-meta, .decided-date, .waited-cell, .epa-cell, .other-role-line, .pager .btn[aria-disabled="true"] (+ ≤640px: 44px card footers, Try again and pager)

/* ── Pager ─────────────────────────────────────────── */
.pager, .pager-info, .pager-actions, .pager-page-size, .pager-page-size-label, .pager-page-size-select

/* ── Password toggle ──────────────────────────────── */
"T339 lane B: the password field": .password-field, .password-toggle (+ [aria-pressed="true"], the eye/eye-off swap, ≤640px), .password-rules, .alert .password-rules-broken

/* ── State panels / skeletons ─────────────────────── */
.state-panel-title, .state-panel-copy, .skeleton, @keyframes skeleton-pulse

/* ── Utilities ─────────────────────────────────────── */
[hidden] (display: none !important; T339), .shadow, .text-center, .mb-3, .font-mono, .code-block (a stored text block shown verbatim, T266), .visually-hidden,
  "Flow 04: two renderings and the fold's words (T350, E2, C9)": .only-wide (hidden ≤640.98px), .only-narrow (hidden ≥641px), .fold-show, .fold-hide,
  "Flow 04: the rung picker and the request fold (T350)": .rung-picker, .rung-choice, .rung-legend, .rung-legend-marker, .rung-legend-list, .section-fold, .section-fold-head, .section-fold-show, .section-fold-owner, .section-fold-body,
  "Flow 04: the way on and the move bar (T350)": .way-on, .way-on-none, .move-reasons--beside (+ ≤640px: 44px note panel and way on)

/* ── Accessibility ────────────────────────────────── */
fieldset, fieldset legend, fieldset.form-group > legend, fieldset.form-group fieldset.form-group (+ > legend),
@media (prefers-reduced-motion: reduce)

/* ── Progress ───────────────────────────────────────── */
"Flow 05: a registrar reads where they stand (T355)", one account in five parts, in the order they were built, so the cascade between them is as built:
  "1. The Trainee's Home (R1)": .targets-line, .targets-note, .progress-group-label, .progress-row--link (+ .progress-bar, .progress-row-meta), .stars-summary,
  "2. My progress: This period, the index and the standing (R3, R4)": .period-card .dashboard-metric-row, .period-ends, .period-lines, .period-line-term, .section-error, .index-section, .clinic-table .index-caption, .clinic-table--index (tbody th, tr.is-paused), .count-cell, .count-figure, .count-meta, .verdict-cell, .verdict-level, .cadence-none, .standing-panel, .standing-rating-meta (+ ≤640px: the stacked caption and row header),
  "3. Block links at phone width (C7, C9)": .progress-row-link, .epa-link, .activity-block-link, .standing-rating-link, .credit-link, .epa-auth-link, .decided-note (+ a) (+ ≤640px: each a 44px block, .decided-row .activity-link, .detail-card--empty .btn),
  "4. The paused mark (C5, C13)": .paused-mark,
  "5. The EPA page and the trajectory (R2, R4, R5; E1)": .details-grid--reverse, .epa-stack, .epa-page-alert, .epa-section-title, .epa-figure-row, .epa-lines, .epa-level-line, .star-level, .activity-cell-epa (+ ≤900px: one column), .trajectory-card, .trajectory-head, .trajectory-figure (a container; @container ≥900px shows the wide drawing), .trajectory-chart(--wide|--narrow|--sized), .trajectory-chart-* (band, below, minimum, exit, rung, lane, today, axis, line, dots, hollow, labels), .trajectory-key(-swatch--below|--exit|--dot|--hollow), .trajectory-table (caption, tbody th), .trajectory-msf (+ ≤640px: the stacked table, .trajectory-card.detail-card)

/* ── Programme ─────────────────────────────────────── */
"Flow 06: watching the programme (T358)", one account in four parts, in the order they were built:
  "1. The reminder and the filter bar (R2-Waiting, R2-Trainees, R2-Registrar)": .reminder-action, .filter-actions (+ ≤640px: 44px and the row's width),
  "2. The registrar page (R2-Registrar)": .registrar-stack (+ > .index-section, > .standing-panel, > .list-section: margin 0),
  "3. The oversight Homes (R2-Home)": .roster-row, .roster-row > .roster-exempt, .coverage-row (+ ≤900px: one column)
  "4. The two lists' tables below 900px (A.7.8a)": .clinic-table--stack-wide (≤900px: stacked as DataTable's Stack)

/* ── The review sitting ─────────────────────────────── */
"Flow 07: stacking and focus clearance (T361)": html (≥641px: scroll-padding-top over the top bar and --sitting-bar-h), .return-link, .activity-page--from-review (≤640px: no trail's back crumb, the return link 44px)
"Flow 07: the review sitting (T361)": .review-page, .review-section-title, scroll-margin-top on the page's focus targets, .review-progress-link, .sitting-bar, .sitting-bar--reader, .sitting-bar--starts, .sitting-bar-line, .sitting-bar-state, .sitting-bar-count, .sitting-bar-mode, .sitting-bar-present, .sitting-bar-sentence, .sitting-bar-as-of, .sitting-bar-actions (≥641px: the chair's sticky, z-index 1; 641–1023px: Present hidden; ≤640px: stacked, 44px), .review-notes-list, .agenda-epa-code, .agenda-epa-title, .agenda-line-detail, .agenda-line-action, .agenda-draft-kept, .agenda-form-row, .agenda-result-row, .agenda-table-container (+ @container agenda below 760px: stacked, .agenda-line.is-editing), .agenda-form, .agenda-form-heading, .agenda-form-standing, .agenda-foot, .snapshot-pick, .snapshot-pick-line, .snapshot-pick-group, .snapshot-pick-more, .chart-jump, .chart-back, .evidence-reader(-back|-heading|-moved), .decision-actions, .decision-actions-text, .quorum-line, .decision-record, .snapshot-group-heading, .dialog-body, .dialog-list (+ ≤640px: 44px row actions, Read, Back and Record)

/* ── The committee calendar ─────────────────────── */
"Flow 08: the committee calendar, shared (T364)": .status-cell, .period-window, .list-section-page, .list-section-count, .choice-row, .choice-group, .choice-group.is-invalid (+ forced colours: a border), .person-cell, .readonly-value (+ ≤640px, inside .committee-calendar: 44px form controls and full-width 44px row and form actions; its header actions and its 44px stack-wide row actions are flow 11's general rules since T373)
"Flow 08: Decisions due (T364)": .trainee-line, .rung-legend > .table-container (+ ≤640px: the trainee line's button 44px)
"Flow 08: the schedule and Committee reviews (T364)": .schedule-grid, .schedule-fields, .field-pair, .review-type-choice (+ label::after: the whole row is the label's hit area, T375), .agenda-preview, .agenda-live, .agenda-count, .agenda-lines (+ <1100px: the Agenda under the fields)
"Flow 08: the panels (T364)": .panel-section, .form-section-title, .panel-seats

/* ── Outcomes, STARs and appeals ────────────────── */
"Flow 09: her review (T366)": .detail-list dd .badge (inside .my-review-page and .my-authorisations, D12), .decision-history, .decision-record p, .decision-replaced, .decision-note, .appeal-list, .appeal-entry(-head|-meta|-outcome|-label|-reason|-reason--clamped|-more), .appeals-who, .appeal-closed, .lodge-block, .lodge-next (+ ≤640px: .my-reviews-list's View 44px; inside .my-review-page, the form's buttons 44px and full width; .appeal-entry-more 44px)
"Flow 09: the committee's appeal (T366)": .review-appeals spacing after .appeal-list, .resolve-form (48rem; .form-grid one column), .check-grid.resolve-outcomes (one column), the refusal after .decision-actions (no phone rule: flow 07's .decision-actions and .review-page .check-grid give the 44px targets)
"Flow 09: the STARs (T366)": .stars-section, .star-grid, .star-card, .star-rationale, .download-result, .issued-review, .clinic-table .has-note, .clinic-table .history-note (flow 03's note row, generalised; + ≤900px: the line joins its stacked row, its cell unpadded, D4; ≤640px, inside .my-authorisations and .entrustment-list: 44px buttons, a failed download's Try again among them (D7), and Issued's link, the cards' Download full width)

/* ── The MSF campaign ───────────────────────────── */
"Flow 10: the MSF pages, shared (T369)": .msf-page, .msf-page .action-result:empty (T372), .msf-page--measure, .section-title(--h3), .msf-stack-card, .msf-centre, .status-card, .status-head, .status-line, .status-note, .status-actions, .trainee-cell, .kind-line, .nowrap, .msf-inline-link, .msf-page dialog .dialog-body ul (+ ≤640px: .msf-header's actions stacked, 44px, full width; .msf-page buttons 44px; the status actions stacked; .msf-page td .actions-cell, a stacked list's row actions, a full-width column, written once here, D9; its dialog's stacked buttons, M10, and its 44px stack-wide row actions, D2, are flow 11's general rules since T373)
"Flow 10: the report (T369)": .threshold-list (.is-met, .is-short, .is-rule), .report-line, .sep, .group-card, .group-avg, .group-question, .group-comments, .groups-intro, .suppressed-line, .release-section, .release-actions, .msf-narrow-field, .stored (+ the report's uses of .section-title, .submit-check, .move-reasons, .alert inside .msf-page)
"Flow 10: the campaign (T369)": .msf-gap-top, .msf-block, .status-split, .count-box, .count-table caption/th/tfoot, .anon-caption, .num, .links-part, .invitee-rows, .invitee-row, .invitee-address, .invitee-group, .add-form, .add-invitee (≤900px: one column, S14), .msf-facts, .msf-facts-wide, .msf-facts .epa-lines, .msf-form-column, .msf-form-cards, .msf-card-title, .template-fold, .template-form, .choice-stack, .epa-checks (+ ≤640px, inside .msf-page: 44px controls, .form-actions stacked, the add form's button full width, the fold's summary and the boxes 44px)
"Flow 10: her reports, the respondent and coverage (T369)": .msf-measure, .my-report, .narrative, .portfolio-links, .respond-card, .account-brand(-mark), .respond-meta, .respond-privacy(-title, -list), .respond-form, .respond-label, .respond-optional, .respond-required, .coverage-windows, .coverage-programme, .coverage-table, .is-covered (+ /msf/respond's .error-summary, .scale-choices, .form-check inside .respond-card)

/* ── Onboarding ─────────────────────────────────── */
"Flow 11: the onboarding pages, shared (T373)": .inv-page, .inv-page--form, .inv-count, .inv-when (span), .action-result .alert / .validation-message / .alert overflow-wrap (M7), .loading-line, .skel-title, .skel-line, .skel-short (+ ≤900px: .clinic-table--stack-wide .btn 44px, S16; ≤640px, on every page: .dialog-card .form-actions stacked column-reverse with 44px full-width buttons, M8; .header-container .actions-cell full width with 44px buttons, M9; .inv-page .btn 44px)
"Flow 11: invitations (T373)": .inv-page .action-result:empty, .delivery, .delivery--sending, .delivery--sent, .delivery--warn (+ .icon), .inv-page .clinic-table th.col-wrap (Delivery's floor, 901 to 1100px), .clinic-table .history-note--warning, .otl, .otl-row, .otl-help, .otl-said:empty (+ ≤640px, inside .inv-page: the link's field over Copy link, both full width and 44px; the form's actions and each role's row 44px; .inv-page .form-actions stacked column-reverse, the primary on top, T373 step 8)
"Flow 11: admission (T373)": .wait-card (+ .dashboard-card-body, h3), .wait-links, .ty-output, .clinic-table .col-actions--single, .clinic-table th.col-wrap--curriculum (+ ≤640px: .wait-card .wait-links a 44px)

/* ── People admin ───────────────────────────────── */
"Flow 12: the people pages, shared (T376)": .people-page (+ > *, .list-section-title, .action-result .alert), .user-page (+ > *, .detail-list dd, .action-result .alert), .user-section (+ > *, h2, h3, .actions-cell), .section-part (+ :first-of-type, > *, ul), .note-panel--form (+ > *, .form-actions), .badge.status-locked (+ ≤640px, inside .people-page and .user-page: 44px controls; .user-page and .note-panel--form .form-actions stacked column-reverse, the primary on top; .user-page .form-actions .btn and .section-part > .btn full width, never a bare .btn, M6; .user-page .choice-group .form-check label 44px, S17)
"Flow 12: assessors and training (T376)": .user-section .action-result:empty
"Flow 12: the record and SSO (T376)": .record-page (+ > *, .action-result .alert, .form-grid + dl.form-group), .record-page and .people-page .action-result:empty, .people-page .form-container > h2 (+ > .form-grid + .form-grid), .not-set-up (+ h2, h2 .icon, p, p + p), .people-page th[scope="row"] .person-cell .group-id (a group's id breaks anywhere) (+ ≤640px: .record-page controls 44px, its .form-actions stacked column-reverse, the primary on top, its buttons and the SSO form's full width)
"Flow 12: users and Home (T376)": .people-filter (+ .form-group, .field-help, .search-grid, .filter-actions), .people-page th[scope="row"] .person-cell span (break-word, check Left 3), .people-page .clinic-table th.col-wrap (Users' Institution and Scope floor, 901 to 1100px), .role-cell, .no-role-cell (+ .field-help), a.dashboard-metric (+ .dashboard-metric-label, :hover), .dashboard-card-footer .field-help, .dashboard-grid .home-institution-list (+ dd, dd p; M7; their card only) (+ ≤640px: .dashboard-grid a.dashboard-metric 44px, .dashboard-grid .dashboard-card-footer wrapping, .people-filter .filter-actions full width)
"Flow 12: the user page (T376)": .role-rows, .role-row (+ :first-child), .role-row-label, .role-row-note, .no-role (+ > *), .choice-help-stack (+ legend, .form-check), .choice-help (+ ≤640px: .user-page .role-row stacked)

/* ── Graduation and exit ────────────────────────── */
"Flow 13: the record (T379)": .record-card-body (+ > p), .ended-line, .record-links (+ li, li:last-child, a), .record-link-plain, .record-link-why, .record-link-none, .record-line (+ ul, a), .record-line-label (+ ≤640px: .record-links a and .record-line a 44px; .my-activities .clinic-table--stack tbody tr.has-note joins its note row, My activities' R3-R07, scoped to its page)
"Flow 13: the export (T379)": .export-page (+ > *, .action-result .alert, .action-result:empty), .export-note (unused since flow 20, T405) (+ ≤640px, inside .export-page: the date controls 44px, Export PDF full width and 44px)
"Flow 13: verify (T379)": .verify-page (+ > *, .action-result .alert and its p, .action-result .alert + .alert: 12px (T405), .detail-list and its dd: minmax(0, 1fr), S21, .alert > .detail-list: 8px above and below), .verify-ids-note (every branch), .hash-value, .cmd-list (+ code) (+ ≤640px, inside .verify-page: the details list one column; .form-control and the form's button 44px, the button full width; the hash field 1rem, so iOS does not zoom)
"Flow 13: the programme's end (T379)": .account-open (+ a), .closed-list (+ th[scope="row"]), .outcome-cell > span:not(.badge) (+ ≤640px: .user-page .account-open a 44px; the profile's controls, stacked role rows and stacked form actions, and the closed list's 44px View, are flow 12's and flow 11's shared rules)

/* ── Data rights ────────────────────────────────── */
"Flow 14: data rights, shared (T387)": .request-id, .data-rights-table tbody th[scope="row"] (+ ≤900px: no rule under it once stacked, review P7) (the list selects' 44px below 641px, .search-container .form-select and .pager .form-select, is the system's, written beside .filter-actions' phone rule under Programme)
"Flow 14: my data rights (T387)": .answer-cell (+ ≤640px, inside .data-rights-page: the reminder checkbox's label a 44px row outside a .choice-group, and a stack-wide row's .btn full width)
"Flow 14: the requests (T387)": .correction-values (+ > .form-group), .dialog-body--scroll (+ ≤1100px: .data-rights-requests' stack-wide table stacked, its row buttons 44px, Q23) (+ ≤640px: .correction-values one column; the queue is .people-page, a request .user-page, whose phone rules serve them)

/* ── The catalogue ─────────────────────────────── */
"Flow 15: curricula (T392)": .curricula-page .curricula-section (+ > *, .action-result .alert, .action-result:empty, > .curricula-section) (the tables StackWide; the phone's 44px controls are .people-page's)
"Flow 15: a curriculum's items (T392)": .curriculum-items-page (+ .form-section-head, the table's .actions-cell wrapping) (+ ≤640px: .form-section-head .btn 44px, decision 2), .curriculum-item-page (+ .detail-list .list-unstyled) (the stack and the checkbox rows moved to flow 16's shared part, T394)
"Flow 15: EPAs (T392)": .epas-page th[scope="row"] (the EPA's label and owner mark wrap inside the cell), .epas-page .clinic-table th.col-wrap--wide (≥1025px: 45%, so a title is not squeezed beside empty auto columns), .epa-page .action-result:empty, .epa-page .epa-text (the record's text keeps its line breaks) (the Active row's 44px moved to flow 16's shared part, T394)
"Flow 15: the move, the rebuild and the scales (T392)": .rebuild-page .action-result:not(:empty) (its step under the bar), .scales-page .clinic-table td[data-label="Levels"] (tabular figures) (the profile's move line is the system's .submit-check inside .user-page; the rebuild is .user-page, the scales .people-page with StackWide, whose phone rules serve them)
"Flow 16: the catalogue, shared (T394)": (≤1024px: the stack-wide tables of .epas-page, .colleges-page and .college-tree-page (the builder's .workflow-readout until flow 21, which stacks it from 1150px), stack, row actions 44px; ≤1150px: .curriculum-items-page's, .curricula-page's and .activity-types-page's (T398's replay: the one-word columns) (the build's sweep, then the replay's 1101px), round 3 S1, check decisions 1 and 2) (+ ≤640px: .user-page .form-check outside a .choice-group, its input and label, a 44px row with a 20px box, R1, in place of flow 15's per-page copies)
"Flow 16: the College's tree and Home (T394)": .college-tree-page .form-section-head (a speciality's h2 and its two actions on one line, wrapping), .college-tree-page .user-section > p (the speciality's line wraps a 2,000-character description) .speciality-page .action-result:empty, .sub-speciality-page .action-result:empty (a record's empty result region takes no row) (the records sit beside .user-page, Home's card in the system's .dashboard-card-footer)
"Flow 16: Colleges and the scales (T394)": .college-page .form-container (one column, 48rem), .scale-page (the levels grid's textareas; .scale-in-use-line, Q16; .scale-levels-actions; ≤900px: the stacked grid's inputs full width), the refusal's parts in its alert (.scale-page/.scales-page .action-result .alert p and ul; .scale-put-back, S14; .scales-refusal-links, S6, ≤640px 44px)
"Flow 16: a curriculum's page and Curricula (T394)": .curriculum-page .action-result:empty, .curriculum-page .form-container (its sections a step apart) and its .form-actions, .curriculum-read-out (Q19's read-out) and its dd
"Flow 16: EPAs, the items and an item's page (T394)": (no rule of its own: the College's items notice bolds its reach with the Alert's own `<strong>`, R3-F05; "Edit this version" is a header action, placed by § 0's Q20 rule; Q14's line and Go to EPAs are a `.detail-card--empty`; EV2's reach line is an info `Alert Role=""` under the result region; the stacks and the checkbox rows are the shared part's)
"Flow 17: the list and the read (T398)": (.workflow-readout, .credit-readout and .versions-readout: a flex column 16px apart with no part's own margin, as .user-section spaces its parts, so the read in words sits in a builder panel as R2-B03–B05, R2-D02 and R2-E03 draw it; the list needs nothing of its own: its release line is one more .person-cell span, and its 1150px stack is the shared part's, C3 (1024px until the replay); the moves table's stack is flow 21's 1150px one since T420)
"Flow 17: the builder (T398)": the owner line and the strip, R1 (a tab's count), S2 (the outline and its stripes); C1's `.tab-bar` and C2's `.builder-two-col` and Show choice are under Builder, in place

/* ── Platform operations ────────────────────────── */
C1 (T400, § 0): no rule of its own; .institutions-page, .jobs-page and .audit-page join the seven selector lists of flow 16's shared ≤1150px stack, .job-runs-page those of its ≤1024px stack, a readability choice (S8)
"Flow 18: Home and the institutions (T400). Lane A.": R1, System health's lines (.health-list, a 30rem `health` container; .health-line, the name and badge in a 10rem column beside the sentences; .health-line-name; .health-line-text with its p and ul; under 30rem the name and badge on one row over the sentences, which is so from 1100 to 1112px, S2); the institutions need no rule of their own (the list's 1150px stack is C1's, the record and the create page are .record-page)
"Flow 18: the jobs and run history (T400). Lane B.": .jobs-page td[data-label="Last run"] .text-sm, .job-runs-page td[data-label="Status"] .text-sm (a run's error, drawn whole, breaks anywhere rather than widen the table, T1); the error's column asks for a share while a row shows one (Last run 25%, Status 30%, the build sweep); Run history's key unbroken from 1151px and Ran by's 9rem floor from 1200px (T400's replay) (the row headers are .people-page's .person-cell rules, S7; the stacks are C1's)
"Flow 18: the audit log and an entry (T400). Lane C.": R2, `.code-block--region` (an entry's payload: a 28rem ceiling and its own scroll, its ring the page's); the build sweep's two: Action's `.col-wrap` header asks for no share, and Result asks for 20% while a row shows a failure's words (the rest of the log is `.people-filter`, the 1150px stack (C1) and `.col-fit--wide`)

/* ── The builder's editors (flow 21) ─────────────── */
"Flow 21: shared (T420). § 0.": S1 `.kept-rule` (the nested list's indent and hairline); S2 `.workflow-diagram` and its marks (`.wd-box`, `--final`, `--apart`, `.wd-label`, `.wd-tag`, `.wd-edge`, `.wd-head`, `.wd-move`; the svg `display: block; max-width: none`, never scaled or scrolled); S3 (≤1150px: `.workflow-readout .clinic-table--stack-wide` stacked, laid out fixed, its header hidden, cells labelled, buttons 44px); S4 (a key under its name breaks only where it would overflow); R1 (the refused and open rows' stripes, scoped to `.workflow-readout`, `.detail-card.is-refused`, their stacked and forced-colours forms); R2 `.condition-row`; lane A's ≤640px block (`.shown-part`, `.section-part`: 44px controls and radio labels)
"Flow 21: lane C (T420).": the diagram's two drawings: the figure a size container, `.wd-lr` hidden by default, four `@container` rules (260, 530, 800, 1070px) showing `.wd-lr` and hiding `.wd-tb` for `.wd-fit-1` … `.wd-fit-4`; forced colours for the diagram's marks (CanvasText, a Canvas halo, the final box Highlight)
```

The Progress section replaced the Trajectory chart section that held T123's chart (2026-10-04, T355): every flow 05
rule is in it, none elsewhere. The Programme section holds every flow 06 rule, none elsewhere (2026-10-05, T358). The
review sitting section holds every flow 07 rule, none elsewhere (2026-10-12, T361). The four Committee calendar sections hold
every flow 08 rule, none elsewhere: the shared one first, then one per page group (2026-10-13, T364). The three Outcomes,
STARs and appeals sections hold every flow 09 rule, none elsewhere: their review, the committee's appeal, the STARs
(2026-10-14, T366). The three Onboarding sections hold every flow 11 rule, none elsewhere: the shared one first,
with the general phone rules flows 08 and 10 had each written for their own pages, then the invitations and the admission
(2026-10-20, T373). Register is on the auth card and needs no rule of its own. The People admin sections hold every
flow 12 rule, none elsewhere: the shared one first, then one per build lane (T376). The four Graduation and exit
sections hold every flow 13 rule but two, one per build lane: what two lanes share is the system's, `.badge-withdrawn`
under Badges and the `.details-list` value column's `minmax(0, 1fr)` under Detail / stack lists (T379). The three Data
rights sections hold every flow 14 rule but one: the shared one first, then one per page lane; the list selects' 44px on
a phone is a system rule for every list, written beside `.filter-actions`' phone rule (T387). The four catalogue sections hold every flow 15
rule, one per build lane, each scoped to its page's own class; the one rule two lanes share is the 1024px stack, written
in a curriculum's items' section for the items list and the EPA list (`.epas-page`) alike (T392, `e10a5f22`, `50ca6470`). The
three Platform operations sections hold every flow 18 rule, one per build lane; the four lists' stacks are C1's
selector-list additions to flow 16's shared stacks, written there (T400, § 0). The two builder's-editors sections hold
every flow 21 rule: § 0's shared one (written by no lane), then lane C's diagram; lanes A, B and D add no section of
their own but lane A's phone block inside the shared one, and the builder's workflow tables left flow 16's 1024px
stack for S3's 1150px one (T420).

When a new section is needed (say `/* ── Badges ── */`), add its heading in alphabetical-ish order inside the existing block and keep the rest of the file untouched.

## Non-negotiables

- One `app.css`. One design system. Component-scoped `.razor.css` only for the layout shell and NavMenu.
- **Every class a page names is defined** (T266): by app.css, or by the component's own `.razor.css`, or it is `reload`
  or `dismiss` on the error bar's buttons, which blazor.web.js reads and nothing styles (2026-09-27, T335, flow 01:
  `dismiss` joined `reload` when the bar's 🗙 became a Dismiss button styled by `.btn` alone; `Design/ErrorBarTests`
  holds that no rule names either). A class the framework puts on at run time
  (an input's `invalid`) is not in a page's markup; a page that wrote one itself would be styling by it, so it must be
  defined. `NavItemLink` writes `active` itself, so `NavItemLink.razor.css` defines it. A class nothing defines styles
  nothing, silently. `Design/DefinedClassTests` reads every `class="…"` in every `.razor` file as Razor writes it (the
  words written out, the literals an `@(…)` can put there, and a
  word glued to an expression or an interpolation hole as the start of a class) and fails on any other. The start of a
  class passes only when it is a whole class itself (`form-select{InvalidClass}`), or in the one file whose expression a
  test holds to app.css (`Alert.razor`'s `alert-@Kind`, by the Alert-kind test, which reads a written-out `Kind` and the
  literals of a `Kind="@(…)"`): never because some defined class starts with it, which let `$"badge badge-{key}"` through
  (T266 review). An allowance the scan does not need fails it too. A class a method returns is out of its sight, which is
  why badges come from `BadgeFor` alone.
- No raw hex colours outside `:root`. No raw spacing outside the `--space-*` scale.
- No `<table class="table">`. Use `.clinic-table` wrapped in `.table-container`.
- Every list page renders loading / empty / error explicitly via `StatePanel` or equivalent.
- Every form page uses `.form-container` + `.form-grid` + `.form-actions`.
- Every dashboard page uses `.dashboard-grid`.
- `IScopedSender` only in interactive components.
- No Bootstrap Icons font. Inline SVG or CSS background-image data URIs.
- No MudBlazor, no Radzen, no jQuery. If a component needs JS, write a 10-line module under `wwwroot/js/` and import it with `IJSRuntime`.
  - **One exemption: the reconnect dialog's script** (`Components/Layout/ReconnectModal.razor.js`, 2026-09-27, T335,
    flow 01). It is the .NET template's collocated module, rewritten, and it must run when the circuit is gone, so it
    cannot be imported through `IJSRuntime`: `ReconnectModal.razor` loads it with a `<script type="module">` through
    `@Assets`. It is as long as the runtime's states make it (§ The reconnect dialog and the error bar).
- **Ask before widening the contract.** New component classes and new tokens are fine; silently deleting or renaming existing ones is not.

## Where this lives in the task graph

- **T010** ships the shell, `app.css` (every section above), `MainLayout`, `NavMenu`, and every `Components/Shared/*` component referenced here. Definition of Done for T010 includes "the list, detail, form, dashboard, and account page patterns above each render cleanly with stub data". Until T010 is done, the rest of the web surface has nothing to lean on.
- **T011** consumes `dashboard-grid` and `detail-card` only. No new global classes.
- **T019** consumes `detail-card`, `form-container`, `form-grid`, `form-actions`, `.btn`, `.clinic-table`, `.validation-summary-errors`. The builder's "Form tab" uses `.detail-card` for each section card and `.detail-card--interactive` for the hoverable add-field affordance. The JSON tabs used a `<textarea class="form-control" style="font-family: monospace">` inside a `.form-container`; since flow 21 (T420) Workflow and Credit are structured editors, their JSON a `textarea.form-control.font-mono` behind Edit as JSON (§ Builder layout).
- Future UI tasks: open this file first. If a pattern you need isn't here, add it here in the same PR as the feature and reference the new section from the task file.

## Reference material

Two read-only reference trees informed this design system. Both were deleted from the worktree on 2026-09-20, long after T010 landed and `app.css` outgrew them. Where they went:

- **ClinicAssist.NET** — the gold standard the token names, class names, spacing scale and layout grid were ported from. Live working copy at `C:\Users\Renier\ClinicAssist.NET`; the files that mattered were `src/ClinicAssist.Web/wwwroot/app.css`, `Components/Layout/MainLayout.razor.css` and `Components/Layout/NavMenu.razor.css`. Copy structure, not palette.
- **The old Wombat** — its GUI was never a gold standard (Bootstrap-coupled tables, ad-hoc inline styles, no design-token discipline) but it **did ship and work**, and its `Views/` folder is the record of which pages users actually navigated for the Wombat-specific workflows ClinicAssist has no equivalent of (EPA management, curriculum items, activity builder, committee views). Recover it from this repo's history: `git worktree add ../wombat-old 55a92c6`.

Neither is needed to work on the design system now — `app.css` is the contract, and this file describes it in full.

## Historical context

The original ClinicAssist `app.css` was ~570 lines by the time its product shipped. Wombat's current one is 37. Every UI task that doesn't explicitly think about the design system leaks hand-rolled styles into its own `.razor` file, and six months later nothing matches. Porting the ClinicAssist skeleton in one go under T010 is cheaper than fighting that drift task by task.

The palette is still TBD. Everything else — token names, class names, spacing scale, layout grid — is locked to the ClinicAssist shape on purpose. Change the colours in `:root`, keep everything else.
