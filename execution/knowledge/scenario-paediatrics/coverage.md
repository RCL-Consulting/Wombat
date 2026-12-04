# Coverage: pages, endpoints and journeys

This file maps the runbook onto the product. It answers three questions:
- **Which steps play each page?** Every routable page file is listed with its `@page` templates, who may open it, and
  the steps whose `Route:` line names it.
- **What is not played, and why?** Pages, flows and states no step can reach, each with its reason.
- **What does each role do?** Every job each role does in the story, with its steps and pages. This index is what the
  GUI redesign is briefed from, and replaying a redesigned flow's steps is its acceptance check.

T294's test (`tests/Wombat.Web.Tests/Scenario/`) enforces the first two sections against the code:
- every `@page` template is named by a step's `Route:` line, or excused under `## Not played`;
- no `## Not played` row excuses a template a step plays;
- `## Pages` names every template, and only real ones.

The other sections are an index, kept by hand. The step lists below were generated from the `Route:` lines of the seven
act and appendix files on 2026-09-26: 324 steps, 68 page files, 80 templates, all 80 played. Step 6.14a (T300) was
added by hand afterwards, so the files now hold 325. Of the 11 endpoints Wombat.Web maps outside the router, steps name
9. T335 (flow 01, 2026-09-27) deleted the placeholder page and its template, so 67 page files and 79 templates remain.
T355 (flow 05, 2026-10-04) added one EPA's page under My progress, `/portfolio/progress/{EpaId:int}`, so 68 page
files and 80 templates. Its build closes, for its replay to confirm, five gaps the steps record: F-2.39a (T306, the
training year on Home, 2.39), T280 at 3.12 (no card is one link around its rows), F-A.7.3a (T328, the standing table's
rating links 44 px at 390, A.7.3), F-6.37a (T304, counts carried at a version move, 6.37, already closed by T304's own
replay) and F-A.7.6a (T323, each chart drawn at its own size and scrolled in its named region, A.7.6).
T358 (flow 06, 2026-10-05) added Programme trainees, a registrar's page under it and Waiting for assessors, so 71 page
files and 83 templates, and seven steps (3.54a–3.54c, A.5.14–A.5.16, A.7.8a), so 332. Its build closes, for its replay
to confirm, the gaps the steps record or the cards showed: T290 at 2.37 (the external member reads every registrar),
T298 at 2.33 and 3.52 (ties by surname), T280 and T325 at 3.30 (each row its own link; no "26 Sept"), B7
(BRIEF § 7: Stalled activities built as Waiting for assessors, with its reminder, and Programme trainees) and B8
(Decision panels in the Coordinator's menu, Entrustment decisions in the speciality admins').
T361 (flow 07, 2026-10-12) rebuilt the review sitting and removed agenda deferral (D53), so Step 4.21 (Defer) went:
331 steps, 71 page files and 83 templates. Its build closes, for its replay to confirm, the gaps the steps record:
F-4.46a (T299's review half: the remit's refusal sits in the Appeals section beside the form, 4.46), F-A.7.13a and
F-A.7.13b (T280: no control on the review page is an unnamed "×", and each section is a region named by its h2,
A.7.13); and the review page's halves of the tasks folded into it: T356 (no scrolled table paints over the top bar),
T273 (an EPA no longer in force marked in the sampling list and the staged lines), T309 item 2 at 4.50 (a formative
check-in reads "Formative check-in" wherever its type shows), T329 at 4.15 (a skeleton while the review loads, a fixed
sentence when it fails), T260 (the notes about who may act re-read after every action) and T324 (a missing
rationale refused in Wombat's words).
T364 (flow 08, 2026-10-13) moved scheduling off Committee reviews onto a page of its own, `/committee/reviews/new`
(ScheduleReview.razor), which the steps that schedule now name: 331 steps, 72 page files and 84 templates. Its build
closes, for its replay to confirm, the gaps the steps record: F-2.22a (T260: a panel's page names the panel, 2.22),
F-4.1a (T280: the pager's page-size select is labelled "Decisions per page", 4.1), F-4.8a (T309 item 1: the Agenda
says the seat is held before Create, 4.8) and F-4.49a (T309 item 3: Formative only folded into Review type as
Formative check-in, 4.49); and the flow's halves of T259 (the panel a holding review sits before), T264 (the focus
after a page turn on Decisions due), T272 and T338 (fixed words for a failure), T324 (the panel's and the schedule's
field messages) and T329 (no "no routing" while Decision panels loads).
T366 (flow 09, 2026-10-14) gave the trainee's review a page of its own, `/committee/my-reviews/{ReviewId:int}`
(MyReview.razor), which My committee reviews' View opens and the steps that read a review now name: 331 steps, 73 page
files and 86 templates. Its build closes, for its replay to confirm, the gaps the steps record: F-4.36a (T319, with
T367: the revocation dialog no longer claims a notice, and the revocation mails the trainee, 4.36), T260's
entrustment-decisions half (Revoke the STAR enabled from the start, a blank reason refused in the dialog, 4.36),
F-4.37a (T324: the revoked certificate names the revoker, 4.37), F-4.43a and F-4.48a (T308: the list's row and her
review's page read the appeal and its outcome, 4.43, 4.48) and F-4.45c (T323: Outcome two radios read whole at every
width, 4.45).
T376 (flow 12, 2026-10-23) gave creating an institution a page of its own, `/admin/institutions/new`
(InstitutionCreate.razor, the Administrator's alone; 1.23 meets its refusal), made `/admin/assessors/edit` a redirect to
the person's page (2.15 types it), and moved an assessor's training onto the user page, `?section=training` (2.14): 331
steps, 78 page files and 88 templates. Its build closes, for its replay to confirm, the gaps the steps record: F-1.6b
(T324: the create form's refusals in Wombat's words), F-1.10a,
F-1.21b and F-2.44a (T291 item 4: Home counts what KGK adopted), F-1.23c (T291 item 8), F-2.14a to F-2.14d (T289, T326,
T324: training on the person's page, no picker), F-2.28b (T323: a role's label and its note apart), F-A.3.1a (T326: the
not-set-up card in her words) and A.7.9's 807 px (T323: Users stacks); and the people pages' halves of T264 (the lock and
a role's Remove confirmed), T280, T286 (another person's sign-in, F7), T324, T325 and T329.
T379 (flow 13, 2026-10-27) gave the staff export a page of its own, `/portfolio/export/{TraineeUserId}`
(ExportTraineePortfolio.razor), reached from "Export ‹name›'s portfolio" in the header of the trainee profile (5.10)
and the committee review (5.12), and drew a former trainee's Home as a card of its own (FormerTraineeRecordCard, under
Home.razor): 331 steps, 79 page files and 88 templates. Its build closes, for its replay to confirm, the gaps the
steps record: F-5.10a (T314: the staff export linked and naming the registrar, 5.10, 5.12), F-5.13a and F-5.13b
(T313, T287: Verify reads either case and says what to enter, 5.13), F-5.21a, F-5.22a, F-5.23a and F-A.7.4a (T311:
Home's card names the end, My authorisations admits a graduate, Export portfolio is in her menu) and F-A.2.9a (T313:
portfolio-export-cleanup retired, A.2.1, A.2.9); and the flow's halves of T280, T323, T325 and T329.
T387 (flow 14, 2026-10-30) rebuilt the three data-rights pages and added Step A.1.8a, which carries an approved
rectification through on the request's page (record a correction, complete the request; F2): 332 steps, 79 page files
and 88 templates, so the Not built row for applying a rectification goes. Its build closes, for its replay to confirm,
the gaps the steps record: F-A.1.1a (T318: the optional-processing box gone, A.1.1 saves nothing), F-A.1.2a and
F-A.1.9a (T319: each decision mailed, the answer on My data rights), F-A.1.2c (T325: SAST), F-A.1.3b (T324: the
filters by label), F-A.1.3c (T323: the request's sections), F-A.1.12a (T276, T264: the pseudonym on the kept request,
the erasure confirmed in a dialog), F-A.5.7a (Request unavailable) and F-A.7.5b (T328: Show with the filters); and the
flow's halves of T280, T316, T329 and T264.
T392 (flow 15, 2026-11-02) folded adoption into Curricula, so `/admin/adoptions` is a redirect to it (1.20 types it), and
gave a curriculum item a page of its own, `/admin/curricula/{Id:int}/items/new` and
`/admin/curricula/{Id:int}/items/{ItemId:int}` (CurriculumItemPage.razor), which the steps that add or edit an item now
name: 332 steps, 80 page files and 90 templates. Its build closes, for its replay to confirm, the gaps the steps
record: F-1.19a (T291: no Create EPA before a discipline is adopted, 1.19), F-1.21a, F-6.22a and F-6.25a (T291 item 1:
no Edit on a national EPA for an institution), F-6.25b (an institution's own EPA marked), F-1.22a (T326: the scales'
reader subtitle) and F-A.7.10a (T323: an item edited on its own page, not in the table); and the flow's halves of T272,
T301 (a held-back version refused, and a new version held back), T323, T325 and T329.
T394 (flow 16, 2026-11-05) made a College's specialities one page, its tree, so
`/admin/specialities/{SpecialityId:int}/sub-specialities` is a redirect to its section (1.13 types it), and admitted the
College admin to the scales list (D57, 1.15): still 332 steps, 80 page files and 90 templates. Its build closes, for its
replay to confirm, the gaps the steps record: F-1.12a and F-6.11a (T291 item 2: no Back to colleges), F-6.1a (T324: a
required field in its label's words), F-6.8a (T264: Delete… asks first) and F-6.13a (T326: Q14's words for a
discipline with no national EPA); T395 (no rung of a scale in use moves or goes); and the flow's halves of T272, T301
(Open for adoption), T324, T329 and T393.
T398 (flow 17, 2026-11-10) rebuilt the activity-type list and builder, with no new page or template: still 332 steps, 80
page files and 90 templates. Its build closes, for its replay to confirm, the gaps the steps record: F-1.25b (T271: the
scale by its name), F-1.27a (T291 item 6: the preview's EPAs), F-1.27b (T324: types and roles by label), F-1.26c and
F-6.14aa (T291 item 3: "Draft saved." after the first save), F-1.31b (T326: a search that matches nothing says so),
F-6.14ab (T334: a system-managed type is written by its release alone) and F-A.7.9a (T280: the builder's tabs are
tabs); and the flow's halves of T300 and T329.
T400 (flow 18, 2026-11-11) rebuilt the platform's operations pages (the Administrator's Home, Institutions and an
institution's record, Scheduled jobs and Run history, the audit log and an entry), with no new page or template: still
332 steps, 80 page files and 90 templates. An institution outside the caller's scope now reads "Institution
unavailable" on its own page, for both roles, so 1.23 and A.5.5 no longer reach `/not-found` (Q17). Its build closes,
for its replay to confirm, the gaps the steps record: F-1.1a, F-A.6.2a and F-A.6.2c (T327: System health's three lines
read their state as words, with no stub and no task id, 1.1, A.6.2), F-A.6.2b (T327: Accounts counts every account but
an erased one), F-1.6a and F-A.6.1a (T326: the Institutions subtitle promises no drill-down), F-3.55a and F-3.56a
(T286: the person by name, never an email), F-3.56b (T277: the trail returns to the rows the entry was opened from),
F-A.2.10a (T324: Ran by a name), F-A.2.10b (T327: Job a select of the keys) and F-A.2.10c (T325: From a South African
day); and the flow's halves of T324, T325, T326, T327 and T329.
T405 (flow 20, 2026-12-01) redrew the portfolio, the STAR certificate and the data-export summary, and recorded every
certificate and summary download, so Verify answers for all three kinds (Q8): Step 5.14a verifies a certificate no
longer in force, and A.1.5 now verifies the summary. 333 steps, 80 page files and 90 templates; the Not built row for
verifying a STAR certificate goes. The replay records the PDFs' page counts and contents' page numbers (M4).
T420 (flow 21, 2026-12-02) gave the activity-type builder its editors: a condition on a section or field (Shown),
Move to section…, a workflow editor of two tables with a derived diagram, a credit editor of a card a rule, Edit as
JSON behind a disclosure, Repeat this section…, and a new type copied from a published one (New from an existing type…
on the list, Copy to a new type on a type's header, both at `/admin/activity-types/new?from=`, a query on a template
already played). Four steps are new: 1.27b (a condition), 1.27c (Repeat), 1.32 (a copy) and 3.18b (the condition on
flow 03's form); 1.28 and 1.29 are played through the editors. 341 steps, 80 page files and 90 templates. Move to
section…, a credit rule written through the editor and a College's copy are drawn on the boards only; the editors'
refusals and states are in `states.md` (Not yet captured, T420).

## Pages

"Who may open it" is the page's own authorisation attribute. A handler behind the page may narrow it further, by
institution, speciality or the record's own people; where that decides what a person meets, the cell says so.

| Templates | Page | Who may open it | Steps |
|---|---|---|---|
| `/` | Home.razor | Any signed-in user | 1.1, 1.8, 1.10, 1.11, 1.21, 1.23, 2.1, 2.8, 2.9, 2.10, 2.18, 2.19, 2.23, 2.25, 2.27, 2.28, 2.31, 2.32, 2.33, 2.34, 2.35, 2.36, 2.37, 2.38, 2.39, 2.40, 2.44, 3.1, 3.5, 3.12, 3.13, 3.15, 3.16, 3.17, 3.24, 3.26, 3.28, 3.30, 3.31, 3.33, 3.34, 3.50, 3.51, 3.52, 3.53, 3.54, 3.54a, 3.54c, 4.1, 4.2, 4.3, 4.4, 4.5, 4.35, 4.39, 4.42, 5.7, 5.8, 5.15, 5.21, 5.23, 5.25, 5.28, 6.10, A.1.1, A.2.1, A.4.1, A.4.6, A.4.7, A.5.3, A.5.9, A.5.10, A.5.11, A.5.12, A.5.13, A.5.16, A.6.1, A.6.2, A.6.3, A.6.8, A.7.3, A.7.4, A.7.5, A.7.6, A.7.7, A.7.8, A.7.8a, A.7.9, A.7.10, A.7.11, A.7.14 |
| `/access-denied` | AccessDenied.razor | Anyone, signed in or not | 1.23, 2.19, 2.32, 4.5, 4.41, 5.22, 6.10, A.5.1, A.5.2 |
| `/account/change-password` | Account/ChangePassword.razor | Any signed-in user | A.4.2, A.4.6, A.7.14 |
| `/account/data-rights` | Profile/DataRights.razor | Any signed-in user | A.1.1, A.1.2, A.1.5, A.1.6, A.1.7, A.1.8a, A.1.9, A.1.11, A.2.3, A.2.5, A.7.3 |
| `/account/forgot-password` | Account/ForgotPassword.razor | Anyone, signed in or not | A.4.4, A.7.12 |
| `/account/link-external` | Account/LinkExternalLogin.razor | Anyone, signed in or not | A.3.3 |
| `/account/login` | Account/Login.razor | Anyone not signed in; a signed-in visitor is sent Home | 1.1, 2.1, 2.8, 2.9, 2.10, 2.18, 2.23, 2.25, 2.27, 2.31, 2.32, 2.33, 2.34, 2.35, 2.36, 2.37, 2.39, 2.40, 4.3, 4.4, 5.15, 5.19, 5.20, 5.28, 6.10, A.1.13, A.3.2, A.3.3, A.4.3, A.4.4, A.4.6, A.4.7, A.5.4, A.6.5, A.6.8, A.7.12, A.7.14 |
| `/account/logout`, `/account/logout-confirm` | Account/Logout.razor | Any signed-in user; anyone else is sent to the sign-in page. A GET to either address draws the Sign out page and signs nobody out; its form posts to `/account/logout/submit` | A.4.7 |
| `/account/profile` | Account/Profile.razor | Any signed-in user | 2.19, 2.41, A.1.8a, A.4.1, A.4.2, A.4.6, A.7.14 |
| `/account/reset-password` | Account/ResetPassword.razor | Anyone, signed in or not; the form only while the reset cookie holds a link that still works, else "Reset link expired" (T340) | A.4.4 |
| `/account/register` | Account/Register.razor | Anyone, signed in or not | 1.8, 1.9, 1.10, 2.8, 2.9, 2.10, 2.11, 2.17, 2.18, 2.27 |
| `/activities/inbox` | Activities/ActivityInbox.razor | Any signed-in user | 3.4, 3.5, 3.11, 3.13, 3.15, 3.16, 3.17, 3.24, 3.26, 3.28, 3.33, 3.51, 5.25, 6.18, A.4.3, A.7.2 |
| `/activities/mine` | Activities/MyActivities.razor | Any signed-in user | 2.19, 3.2, 3.6, 3.20, 3.25, 3.48, 5.28, 6.19, 6.24, 6.41, A.2.7, A.7.3 |
| `/activities/new` | Activities/NewActivity.razor | Any signed-in user | 2.19, 2.42, 2.43, 3.1, 3.8, 3.9, 3.10, 3.12, 3.14, 3.18, 3.18b, 3.19, 3.20, 3.21, 3.22, 3.23, 3.25, 3.27, 3.29, 5.22, 5.24, 6.16, 6.19, 6.20, 6.27, 6.37, A.2.7, A.6.6, A.7.1 |
| `/activities/{ActivityId:int}` | Activities/ActivityView.razor | Any signed-in user; an activity opens only to its subject, its author, the people it names and their overseers, and reads "Activity unavailable" to anyone else | 3.2, 3.3, 3.4, 3.5, 3.6, 3.10, 3.11, 3.12, 3.13, 3.14, 3.15, 3.16, 3.17, 3.18, 3.19, 3.20, 3.21, 3.22, 3.23, 3.24, 3.25, 3.26, 3.27, 3.28, 3.29, 3.33, 4.17, 5.24, 5.25, 6.16, 6.18, 6.19, 6.24, A.2.7, A.5.6, A.7.1, A.7.2 |
| `/admin/activity-types` | Admin/ActivityTypes/ActivityTypesList.razor | Administrator, CollegeAdmin, InstitutionalAdmin; each row offers Edit where the caller may write the type and View elsewhere, and New activity type only to a caller with a scope to create in (T300), with New from an existing type… beside it, whose dialog offers the published types the list shows that no release writes (T420, Q18) | 1.24, 1.26, 1.27c, 1.31, 1.32, 6.14a |
| `/admin/activity-types/new`, `/admin/activity-types/{ActivityTypeId:int}` | Admin/ActivityTypes/ActivityTypeEdit.razor | Administrator, CollegeAdmin, InstitutionalAdmin; a type the caller may not write opens read-only, as does a system-managed type to everyone (T334, T398), and Scope offers only the scopes the caller may write: an InstitutionalAdmin her institution, a CollegeAdmin his College's specialities and sub-specialities (T300, D52); an id the caller may not open (one their list does not show, T422), or that names no type, reads "Activity type unavailable" (T398); `?from=‹id›` on `/new` copies a type only as the list's dialog would offer it, and is Unavailable otherwise (T420, Q18) | 1.25, 1.26, 1.27, 1.27b, 1.27c, 1.28, 1.29, 1.30, 1.32, 6.14a, A.7.9, A.7.14 |
| `/admin/adoptions` | Admin/Adoptions/AdoptionsList.razor (a redirect to Curricula since T392) | Administrator, InstitutionalAdmin | 1.20 |
| `/admin/assessors` | Admin/Assessors/AssessorsList.razor | Administrator, InstitutionalAdmin | 2.14, 2.15, 2.44 |
| `/admin/assessors/edit` | Admin/Assessors/AssessorProfileEdit.razor | Administrator, InstitutionalAdmin; since T376 (S10) a redirect kept for old links: a profile id in the caller's scope opens its person's page at Assessor training, anything else reads "User unavailable" | 2.15 |
| `/admin/audit` | Admin/Audit/AuditList.razor | Administrator, InstitutionalAdmin | 3.55, 3.56, 3.57, 4.38 |
| `/admin/audit/{Id:guid}` | Admin/Audit/AuditDetail.razor | Administrator, InstitutionalAdmin | 3.56, 3.57, 4.38 |
| `/admin/colleges` | Admin/Colleges/CollegesList.razor | Administrator | 1.2, 1.3, 6.1, 6.2, 6.3, 6.7 |
| `/admin/colleges/new`, `/admin/colleges/{Id:int}` | Admin/Colleges/CollegeEdit.razor | Administrator | 1.3, 6.1, 6.2, 6.10 |
| `/admin/colleges/{CollegeId:int}/specialities` | Admin/Institutions/SpecialitiesList.razor (the College's tree: each speciality a section, its sub-specialities its rows, since T394) | Administrator, CollegeAdmin | 1.12, 1.13, 1.14, 6.3, 6.4, 6.7, 6.11, 6.12 |
| `/admin/colleges/{CollegeId:int}/specialities/new`, `/admin/colleges/{CollegeId:int}/specialities/{Id:int}` | Admin/Institutions/SpecialityEdit.razor | Administrator, CollegeAdmin | 6.3, 6.11 |
| `/admin/curricula` | Admin/Curricula/CurriculaList.razor | Administrator, CollegeAdmin, InstitutionalAdmin | 1.17, 1.19, 1.20, 1.21, 6.13, 6.17, 6.22, 6.26, 6.29, 6.30, 6.31, 6.32, 6.33, 6.38, A.7.10 |
| `/admin/curricula/new`, `/admin/curricula/{Id:int}` | Admin/Curricula/CurriculumEdit.razor | Administrator, CollegeAdmin | 6.13, 6.29, 6.31, A.7.10 |
| `/admin/curricula/{Id:int}/items` | Admin/Curricula/CurriculumItemsEdit.razor | Administrator, CollegeAdmin, InstitutionalAdmin | 1.18, 1.21, 6.13, 6.17, 6.22, 6.26, 6.29, 6.30, 6.33, A.7.10 |
| `/admin/curricula/{Id:int}/items/new`, `/admin/curricula/{Id:int}/items/{ItemId:int}` | Admin/Curricula/CurriculumItemPage.razor | Administrator, CollegeAdmin, InstitutionalAdmin; an item the caller may not change opens as its record (P2) | 1.21, 6.26, 6.30, 6.33, A.7.10 |
| `/admin/curriculum-progress` | Admin/CurriculumProgress/CurriculumProgressRebuild.razor | Administrator | 6.38 |
| `/admin/data-rights` | Admin/DataRights/RequestsList.razor | Administrator, Coordinator; a Coordinator sees their own institution's requests | A.1.3, A.1.8, A.1.8a, A.1.12, A.7.5 |
| `/admin/data-rights/{Id:guid}` | Admin/DataRights/RequestDetail.razor | Administrator, Coordinator; a Coordinator decides their own institution's requests, never their own (T387, F9) | A.1.3, A.1.8, A.1.8a, A.1.12, A.5.7 |
| `/admin/entrustment-decisions` | Admin/EntrustmentDecisions/Index.razor | Administrator, InstitutionalAdmin, SpecialityAdmin, SubSpecialityAdmin | 4.35, 4.36, 4.37, 5.7, 6.22, A.7.7 |
| `/admin/entrustment-scales` | Admin/EntrustmentScales/EntrustmentScalesList.razor | Administrator, CollegeAdmin, InstitutionalAdmin; only an Administrator is offered Create scale, Edit and Delete… (D57, T394) | 1.4, 1.15, 1.22, 6.5, 6.6, 6.8, 6.9 |
| `/admin/entrustment-scales/new`, `/admin/entrustment-scales/{Id:int}` | Admin/EntrustmentScales/EntrustmentScaleEdit.razor | Administrator | 1.4, 6.5, 6.6, 6.10 |
| `/admin/epas` | Admin/Epas/EpasList.razor | Administrator, CollegeAdmin, InstitutionalAdmin | 1.16, 1.19, 1.21, 6.14, 6.17, 6.22, 6.23, 6.25, 6.28, A.7.10 |
| `/admin/epas/new`, `/admin/epas/{Id:int}` | Admin/Epas/EpaEdit.razor | Administrator, CollegeAdmin, InstitutionalAdmin | 6.14, 6.17, 6.23, 6.25, 6.28 |
| `/admin/institutions` | Admin/Institutions/InstitutionsList.razor | Administrator | 1.6, A.5.2, A.6.1, A.7.11 |
| `/admin/institutions/new` | Admin/Institutions/InstitutionCreate.razor | Administrator; an InstitutionalAdmin is refused as access denied (T376, S12) | 1.6, 1.23 |
| `/admin/institutions/{Id:int}` | Admin/Institutions/InstitutionEdit.razor | Administrator, InstitutionalAdmin; only an Administrator deactivates one, and an InstitutionalAdmin edits her own, another's reading as Institution unavailable (T400, Q17) | 1.6, 1.23, A.5.5, A.6.1, A.6.3 |
| `/admin/invitations` | Admin/Invitations/InvitationsList.razor | Administrator, InstitutionalAdmin | 1.5, 1.7, 1.11, 2.1, 2.7, 2.12, 2.16, 2.17, 2.26, 2.28, 2.32 |
| `/admin/invitations/new` | Admin/Invitations/InviteAPerson.razor | Administrator, InstitutionalAdmin; College admin is offered to the Administrator only | 1.5, 1.7, 2.1, 2.2, 2.3, 2.4, 2.5, 2.6, 2.7, 2.16, 2.17, 2.44 |
| `/admin/jobs` | Admin/Jobs/ScheduledJobsList.razor | Administrator | 3.32, A.2.1, A.2.2, A.2.4, A.2.6, A.2.8, A.2.9, A.2.10, A.5.1, A.5.2, A.7.11 |
| `/admin/jobs/runs` | Admin/Jobs/ScheduledJobRunsList.razor | Administrator | A.2.10, A.7.11 |
| `/admin/specialities` | Admin/Institutions/MySpecialitiesRedirect.razor | Administrator, CollegeAdmin | 1.12, 6.11 |
| `/admin/specialities/{SpecialityId:int}/sub-specialities` | Admin/Institutions/SubSpecialitiesList.razor (a redirect to the College's tree, at the speciality's section, since T394) | Administrator, CollegeAdmin | 1.13 |
| `/admin/specialities/{SpecialityId:int}/sub-specialities/new`, `/admin/specialities/{SpecialityId:int}/sub-specialities/{Id:int}` | Admin/Institutions/SubSpecialityEdit.razor | Administrator, CollegeAdmin | 1.14, 6.4, 6.7, 6.12 |
| `/admin/sso/group-mappings` | Admin/Sso/GroupMappings.razor | Administrator, InstitutionalAdmin | A.3.1 |
| `/admin/trainees` | Admin/Trainees/PendingTraineesList.razor | Administrator, InstitutionalAdmin | 2.28, 2.29, 2.30, 5.10, 5.16, 5.17, 5.27, 6.34, 6.36, A.1.14, A.7.9 |
| `/admin/trainees/admit` | Admin/Trainees/AdmitRegistrar.razor | Administrator, InstitutionalAdmin; a registrar waiting in the caller's scope, any other id reads as not found | 2.29, 2.30 |
| `/admin/trainees/edit` | Admin/Trainees/TraineeProfileEdit.razor | Administrator, InstitutionalAdmin | 2.30, 5.10, 5.16, 5.17, 5.27, 6.34, 6.36, A.7.9 |
| `/admin/users` | Admin/Users/UsersList.razor | Administrator, InstitutionalAdmin | 2.12, 2.13, 2.28, 2.44, 5.17, A.1.14, A.4.5, A.5.1, A.6.4, A.6.9, A.7.9 |
| `/admin/users/{UserId}` | Admin/Users/UserDetail.razor | Administrator, InstitutionalAdmin; since T376 it holds an Assessor's training (`?section=training` opens it) | 2.12, 2.13, 2.14, 2.15, 2.28, 5.17, A.4.5, A.5.5, A.5.15, A.6.4, A.6.7, A.6.9, A.7.9, A.7.14 |
| `/committee/decisions-due` | CommitteeDecisions/DecisionsDue.razor | Coordinator, Administrator, InstitutionalAdmin, SpecialityAdmin, SubSpecialityAdmin | 4.1, 4.2, 4.3, 4.4, 4.5, 4.9, 4.10, 4.12, 4.34, 4.37, 4.49, 5.1, 5.2, A.1.10, A.7.5, A.7.7, A.7.8 |
| `/committee/my-reviews` | CommitteeDecisions/MyReviews.razor | `TraineeOrFormerTrainee`: Trainee, or a former trainee (trainee record; T403, Q18); the list only, each row's View opening her review's page (T366) | 4.41, 4.42, 4.43, 4.48, 4.51, 5.8, 5.22 |
| `/committee/my-reviews/{ReviewId:int}` | CommitteeDecisions/MyReview.razor | `TraineeOrFormerTrainee`: Trainee, or a former trainee (trainee record; T403, Q18); only the review's own trainee, once it is ratified or later, whatever role they act in; any other id flow 01's "Page not found" (T366, F8) | 4.41, 4.42, 4.43, 4.48, 4.51, 5.8 |
| `/committee/panels` | CommitteeDecisions/PanelsList.razor | CommitteeMember, Coordinator, Administrator, InstitutionalAdmin, SpecialityAdmin, SubSpecialityAdmin | 2.20, 2.23, 2.24, 2.25, 2.32, 2.35, 2.37, 4.13, 4.14, A.7.7 |
| `/committee/panels/new`, `/committee/panels/{PanelId:int}` | CommitteeDecisions/PanelEdit.razor | Administrator, InstitutionalAdmin, SpecialityAdmin, SubSpecialityAdmin | 2.21, 2.22, 2.23, 2.25, 2.32, 4.13 |
| `/committee/reviews` | CommitteeDecisions/ReviewsSchedule.razor | Coordinator, Administrator, InstitutionalAdmin, SpecialityAdmin, SubSpecialityAdmin, CommitteeMember | 4.6, 4.7, 4.8, 4.11, 4.12, 4.15, 4.22, 4.26, 4.28, 4.30, 4.31, 4.32, 4.33, 4.44, 4.45, 4.49, 5.3, 5.12, 5.29, A.1.10, A.1.14, A.7.6, A.7.8, A.7.14 |
| `/committee/reviews/new` | CommitteeDecisions/ScheduleReview.razor | Coordinator, Administrator, InstitutionalAdmin, SpecialityAdmin, SubSpecialityAdmin | 4.2, 4.6, 4.7, 4.8, 4.9, 4.10, 4.49, 5.2, 5.29, A.1.10 |
| `/committee/reviews/{ReviewId:int}` | CommitteeDecisions/ReviewDetail.razor | CommitteeMember, Coordinator, Administrator, InstitutionalAdmin, SpecialityAdmin, SubSpecialityAdmin | 4.6, 4.7, 4.9, 4.10, 4.11, 4.15, 4.16, 4.17, 4.18, 4.19, 4.20, 4.22, 4.23, 4.24, 4.25, 4.26, 4.27, 4.28, 4.29, 4.30, 4.31, 4.32, 4.33, 4.41, 4.44, 4.45, 4.46, 4.47, 4.49, 4.50, 5.2, 5.3, 5.4, 5.5, 5.6, 5.12, A.1.10, A.1.14, A.7.6, A.7.13, A.7.14 |
| `/Error` | Error.razor | Anyone, signed in or not (static; T321) | A.5.8 |
| `/msf/campaigns` | MultiSourceFeedback/CampaignsList.razor | Coordinator, Administrator | 3.34, 3.38, 3.41, 3.46, 3.49, A.4.7, A.7.5 |
| `/msf/campaigns/new` | MultiSourceFeedback/NewCampaign.razor | Coordinator, Administrator | 3.34, 3.35, 3.38 |
| `/msf/campaigns/{CampaignId:int}` | MultiSourceFeedback/CampaignEdit.razor | Coordinator, Administrator | 3.35, 3.36, 3.37, 3.38, 3.43, 3.44, A.7.5 |
| `/msf/coverage` | MultiSourceFeedback/ProgrammeCoverage.razor | Coordinator, Administrator | 3.49 |
| `/msf/my-reports` | MultiSourceFeedback/MyMsfReports.razor | Trainee, or a trainee record (`TraineeOrFormerTrainee`, T404); a trainee reads only her own released reports | 3.47, 5.22 |
| `/msf/my-reports/{CampaignId:int}` | MultiSourceFeedback/MyMsfReport.razor | Trainee, or a trainee record (`TraineeOrFormerTrainee`, T404); only the subject's own released report, any other id goes to her list with one alert | 3.47 |
| `/msf/reports/{CampaignId:int}` | MultiSourceFeedback/CampaignReport.razor | Coordinator, Administrator | 3.41, 3.44, 3.46 |
| `/msf/respond` | MultiSourceFeedback/MsfRespond.razor | Anyone, signed in or not (a static page) | 3.39, 3.40, 3.42, 3.45 |
| `/not-found` | NotFound.razor | Anyone, signed in or not | 3.31, A.5.4 |
| `/portfolio/authorisations` | Portfolio/MyAuthorisations.razor | Trainee, or a former trainee (trainee record; T379, Q3) | 4.39, 4.42, 5.8, 5.22 |
| `/portfolio/export` | Portfolio/ExportPortfolio.razor | Any signed-in user; the person's own portfolio, a Trainee's menu item and a former trainee's personal link (T379, Q2); with no trainee profile, "Portfolio unavailable" (Q19) | 5.9, 5.23 |
| `/portfolio/export/{TraineeUserId}` | Portfolio/ExportTraineePortfolio.razor | Any signed-in user; staff who oversee the registrar (the export command's own check, `MayExport`), reached from "Export ‹name›'s portfolio" in the header of the trainee profile, the committee review and the registrar's programme page (T379, F1); anyone else, an unknown id or an erased person "Portfolio unavailable" (Q19) | 5.10, 5.12 |
| `/portfolio/progress/{EpaId:int}` | Portfolio/EpaProgress.razor | Trainee, or a former trainee (trainee record); the caller's own curriculum's EPAs only, any other id "Page not found". Reached from My progress's index, Home's Furthest short and My authorisations rows, My activities' Credit links, a completed activity's Open My progress, and an ended record's EPA codes (T355) | 3.6, 3.7, 3.48, 5.26, 6.15, 6.19, 6.21, 6.24, 6.27, A.7.3 |
| `/portfolio/progress` | Portfolio/MyProgress.razor | Trainee, or a former trainee (trainee record) | 2.19, 2.39, 2.40, 3.7, 3.48, 4.40, 5.15, 5.19, 5.20, 5.26, 5.28, 6.15, 6.19, 6.21, 6.24, 6.27, 6.35, 6.37, 6.39, 6.40, 6.41, A.7.3, A.7.4 |
| `/portfolio/verify` | Portfolio/VerifyExport.razor | Anyone, signed in or not (a static page) | 5.13, 5.14, 5.14a, 5.23, A.1.5, A.7.12 |
| `/programme/trainees` | Programme/ProgrammeTrainees.razor | CommitteeMember, SpecialityAdmin, SubSpecialityAdmin, Coordinator; read as one role, scoped by it (T358, E4) | 3.54a, 3.54b, A.5.16, A.7.8a |
| `/programme/trainees/{ProfileId:int}` | Programme/ProgrammeTraineeDetail.razor | CommitteeMember, SpecialityAdmin, SubSpecialityAdmin, Coordinator; one registrar in the scope of the role read as (T358, C2) | 3.54b, A.5.14, A.7.8a |
| `/programme/waiting` | Programme/WaitingForAssessors.razor | SpecialityAdmin, SubSpecialityAdmin, Coordinator; read as one role, scoped by it (T358, E4) | 3.31, 3.54c, A.5.10, A.5.15, A.7.8a |

## Not played

No template is unplayed. Every one of the 88 templates is named by at least one step's `Route:` line, so this section
has no rows. A row added here must name, in backticks, a template that no step plays, with its reason (T294).

## Flows and states not played

Pages that are played but carry flows or states no step reaches. Each is either not built, needs something the replay
environment lacks, or has no reason to happen in the story. Where a state can still be reached from a step's database
state, `states.md` is where it belongs.

| Flow or state | Why no step plays it | Where it belongs |
|---|---|---|
| Institutional sign-in against a provider: `/account/sso-challenge/{providerKey}` to the identity provider and back to `/account/sso-callback`. This covers provisioning by group mapping, an unmatched group landing as PendingTrainee, Administrator never granted by SSO, the refusal of a deactivated or other-institution account, and the verified-email rules. | Needs an identity provider; `Sso:Providers` is empty on dev. The invariants are unit-tested (`SsoGroupMapperTests`, `SsoGroupMappingCommandTests`, `SsoScopeGuardTests`). A.3.2 and A.3.3 play the no-provider states. | A replay against a test IdP |
| Linking an account on `/account/link-external` with an institutional sign-in in progress, and its post, `/account/link-external/submit` (password check, throttle, lockout) | Needs an identity provider to start an external sign-in. A.3.3 plays only the expired state. | A replay against a test IdP |
| Adding and deleting SSO group mappings on `/admin/sso/group-mappings`: the form (Provider and Institution read out, a Wombat role select of staff roles only, never Trainee or Pending trainee, T333, and never Institutional admin to an Institutional admin, Q19), its result, the Delete dialog (F8) and a removed provider's read-only rows (S5) | The form appears only when a provider is configured. A.3.1 plays the not-set-up card. T288's cross-institution refusal and Q19's are unit-tested. | `states.md`, on a scratch instance with a provider; a replay against a test IdP |
| Removing an institutional sign-in on My account: the Remove dialog with and without a password, its post `/account/external-logins/remove`, its refusals (a wrong password, the throttle, the last way in) and the lock a fifth wrong password causes | Needs an account with a linked institutional sign-in, and so an identity provider. The card's results are reachable as typed codes (`states.md` § Typed codes). | A replay against a test IdP |
| Another person's institutional sign-in on their user page: listed by its provider, removed with its dialog, and refused when it is the account's last way in (T376, F7, Q10); an account that signs in only through its institution, whose Password part offers no field (F3) | Needs an account with a linked institutional sign-in, and so an identity provider; every cast account signs in with a password. | `states.md`, by a scratch row in `AspNetUserLogins`; a replay against a test IdP |
| Change password for an account that signs in only through its institution: the page's reason and Back to My account in place of the form; My account's How you sign in with no Password row | Needs an SSO-provisioned account (no Wombat password); every cast account has one. | A replay against a test IdP |
| The lock a fifth wrong current password on Change password causes: the session ends and the sign-in page gives the lock notice (T339, E2) | A.4.2 plays one wrong current password; five would lock Dr Khumalo for 15 minutes and end her other session before A.4.3. | `states.md`, on a scratch database |
| Change password or Remove for an account someone else has already locked: refused on the page with the wait, the session kept (T339 review) | No step locks an account from outside while its owner is signed in. | `states.md`, on a scratch database |
| Change password refused by the sign-in throttle ("Too many attempts from this network. …") | Needs ten failed password checks from one address within five minutes; no step fails that often. | `states.md` (typed, or on a scratch database) |
| The sign-in page with scripts blocked (no Show toggle; signing in still works), and a signed-in visitor opening `/account/login` (sent Home) | No step blocks scripts or opens the sign-in page while signed in. | `states.md` |
| `/Error` reached through an unhandled exception | Outside Development only (`ErrorPages`, T321); the replay runs in Development, whose developer exception page answers instead. `Hosting/ErrorPageFlowTests` plays it; A.5.8 plays the page by its address. | Reported at A.5.8 |
| Three of the five features the nav once linked as "Coming soon": Recent activities (Assessor), STAR review queue (SpecialityAdmin, SubSpecialityAdmin) and System (Administrator) | Not built, and not offered: the nav links to no unbuilt page, and the placeholder page is gone (T335, flow 01). Recent activities and System were dropped; the STAR review queue is not restored, Entrustment decisions taking its place in the speciality admins' menu (T358). The other two are built: Stalled activities as Waiting for assessors and Programme trainees (T358, flow 06). The menus are read at 3.31, 3.51–3.53 and A.5.9–A.5.13. | Dropped, or flow 09 |
| Reassigning a waiting request to another assessor, or its author naming another once theirs can no longer be named | Built (T359, T412; CUSTOMIZATION.md § Reassigning a waiting request): Reassign… on Waiting for assessors, and Name another assessor on the activity page. Played on a scratch copy only (A.5.15a, A.5.15b), so the story keeps every request with its assessor. | A.5.15a, A.5.15b (scratch) |
| An email when an activity is requested, completed, declined or returned | Decided and built (T320, T403): a move mails the person the new state names, and the registrar when someone else moves it; the actor is never mailed about their own move, and a draft, a save or a registrar's cancel mails nobody (`ActivityMovedEmail`, R3-A01 to A05). Steps 3.3, 3.5, 3.11 to 3.17, 3.21 to 3.29, 3.33, 5.24, 5.25, 6.16, 6.18, A.2.7, A.7.1 and A.7.2 play it. Not played: a creator filing and submitting for a registrar (the registrar is mailed too), and a generic type's accept (the registrar is mailed "… moved to Accepted"); no step makes either move. | D58 |
| An assessor's training status (`AssessorProfile.TrainingStatus`) changing an assessment | Nothing on the activity path reads it (2.14 records it). | Undecided |
| An invitation's Delivery reading "Sent", or "check the address" after a second failure | The replay logs mail (`Email__SmtpHost` unset), so nothing reports a delivery or a refusal. Rows read "Being sent", then "Not delivered" with its note row. | `states.md`, with an SMTP sink |
| The Administrator adopting for an institution under Curricula's "An institution's curricula" (Institution and Show, then Adopt… for it; T392, R3-A10, A11) | The story's InstitutionalAdmin adopts for her own institution (1.20, 6.32). | `states.md` |
| Discard draft in the activity-type builder, which asks first in both of its bodies (T398, Q14) | The story publishes KGK's draft (1.30) and keeps the College's unpublished (6.14a), discarding neither. | `states.md` (scratch, post-appendix) |
| The activity-type builder's other questions and refusals: Publish asking on warnings (Q16), deactivating at Save draft or at Publish (Q15, Q17), a refusal at Details (the key taken, a field left empty) and at a section | The story's one publish is a first version, with nothing to warn of (1.30); no step deactivates a type; its refusals are a field's and a move's (1.27, 1.28). | `states.md` (scratch, post-appendix) |
| The empty activity-type catalogue, and a College admin whose College has no speciality (the list's subtitle and the builder's no-scope notice) | Every caller in the story can read the seeded types, and Dr Kruger's College holds Paediatrics. | `states.md` (scratch) |
| Move to section… on a field, a credit rule written through the credit editor, and a College's copy of its own instrument (T420, flow 21's Illustrations) | KGK's teaching log has one section and credits nothing, and the College saves no draft on a seeded type (D52); 1.32 copies an institution's type. | `states.md` (scratch, post-appendix), and the boards |
| The builder's flow 21 refusals and states: a condition naming a deleted field, two conditions that never all hold, a rule kept as written, a workflow refusal at a move, Edit as JSON open and waiting, a Counts refused, Repeat refused, a name another type holds, the copy dialog's refusal and its unavailable trigger, Copy to a new type over unsaved edits | The story's builder steps refuse only Step 1.27's duplicate key and Step 1.28's field: rule. | `states.md` (Not yet captured, T420) |
| Deactivating a College, speciality or sub-speciality | Two things read their Active flag (D56): a new invitation cannot name an inactive one, and an institution can give no one a role for it. Nothing else does: its EPAs, curricula and registrars carry on. No step deactivates one, since each would change who can be invited, and given a role, mid-story; Deactivate… asks first (T394, D56, T264). | `states.md` (scratch, post-appendix) |
| Removing a curriculum item (its ConfirmDialog, T222) | Every item measures registrars still in training. | `states.md`, on a scratch curriculum |
| An InstitutionalAdmin deactivating and reactivating a local EPA | The story pauses a national EPA (6.17, 6.23); the local variant was browser-checked in T196. | `states.md` |
| Rebuilding one trainee's progress | `RebuildCurriculumProgressCommand` takes a trainee, but no page offers it; 6.38 rebuilds everyone. | Not built |
| Scale edits that refuse or warn: removing a rung a pinned curriculum item needs (Q6, Q18), moving or removing a rung on a scale in use (Q16, T395), and a rename that unbinds a form bound by name (T253) | Only the CNSA scale is edited, while nothing uses it (6.5, 6.6). On a scale in use the page offers no Up, Down or Remove (1.4), so Q6's and Q16's refusals reach it only from a page read before the scale came into use; a handler test holds each (T394). | `states.md` |
| The College adding nationally an EPA that an institution already holds as its own item | Decided (T394, Q10, T242): the refusal names the institution that holds it. The story avoids it: KGK's item names KGK-001, and PAED-016 goes onto 11.2 only. | `states.md` (a stale page) |
| A re-submission after a return, on a type that credits | No seeded type both credits and returns. 3.14–3.17 play the return on a reflective exercise, where lateness is never recorded. | A seed that credits and returns |
| A seeded procedure-log instrument | The CPSA catalogue has none; the generic `procedure_log` belongs to the Demo speciality. KGK's teaching log stands in (3.18, 3.19). | The College |
| The Random Case Analysis, Chart-Stimulated Recall and Clinical Audit instruments, filed | Offered to a registrar (2.42) but never filed. | A later replay |
| A learner-feedback campaign (`learner_feedback_cpsa` on PAED-015) | Outside every act's brief. | A later replay |
| MSF patient respondents | `CreateMsfTemplateCommandValidator` requires patient responses to be off, so the Patient group is never offered (3.36). | By design |
| An MSF report blocked from release (short of responses or groups); `/msf/respond` refusing an expired, revoked or unrecognised link | The story's campaign is released. Only "already used" (3.40) and "request closed" (3.45) are played. | `states.md` |
| The MSF auto-close and expiry-reminder jobs acting on a campaign | The appendix runs both with no open campaign (A.2.9). | `states.md` |
| An entrustment-only review (T131 slice 5) | Act 4 schedules only progression reviews; one committee decides every EPA, so no panel sits as another committee (T431). | `states.md`, a semester-1 entrustment-only review |
| Agenda lines "Decided elsewhere" and "no longer decided", and Remove of a STAR that no longer fits (T235) | Each needs two sittings in one window, a STAR revoked mid-review, or a curriculum change between recording and ratifying. | `states.md` |
| Appeal outcome Dismissed | The story's one appeal is remitted (4.47); 4.45 reads the other outcome on the form. There is no Upheld (T307, D51). | `states.md` |
| The review page's sitting sentence (`#sitting-sentence`) for a chair who can no longer act, with Start refused then (T256, E2), and for a trainee now elsewhere (T182, T213) | Nobody in the story loses the role, moves or is deactivated mid-review. | `states.md` |
| The Administrator on Decisions due and on a review (no ratify or appeal bypass, D46) | The Administrator acts only in Act 1, Act 6 and the appendix. | `states.md` |
| A graduate filing an activity about herself | Undecided. 5.22 opens the page, which admits her, and files nothing. | A decision first |
| Verify's answers for a STAR certificate in force, revoked or past its expiry (R3-V01, V02) | 5.14a plays one superseded certificate; no step verifies another. | A later replay |
| A graduate appealing her final review | 5.8 reads the form; Act 4 plays an appeal. | — |
| Mark complete or Deactivate refused for a day before the programme started | Only the after-today refusal is played (5.16). | `states.md` |
| "Run now" refused while the same job is running | Depends on timing (`ScheduledJobDispatcher.AlreadyRunning`). | `states.md` |
| An erasure refused because the person changed at the same moment (`ErasureExecutor.PersonChanged`) | Needs a concurrent write. | `states.md` |
| `/health` reporting Unhealthy | Needs PostgreSQL stopped mid-replay. A.6.10 plays the healthy state. | `states.md` |
| A pending trainee's pages, and `/msf/respond`, at 390 px | No pending trainee or open campaign exists when the appendix runs. | `states.md`, from Act 2's and Act 3's states |
| An invitation past its last day unused: Invitations' Expired, not used and its Invite again, and Register's "Invitation expired" (T373, Q9, F7) | Every invitation in the story is used or revoked within its 14 days. | `states.md`, by moving `ExpiresOn` back on a scratch invitation |
| Invite a person's address refusals (an address that has an account, or an active invitation, here or elsewhere: N15 to N18), and its nothing-adopted warning (N26) | Every address the story invites is new, and KGK adopts before it invites. | `states.md` |
| Register for a visitor signed in on the browser ("Signed in as someone else", G18), a form posted after the register cookie's 30 minutes (G16), and a link with no token (G13) | No step opens a link while signed in, waits half an hour on the form, or cuts a link short. | `states.md` |
| Admit's refusals and warnings: a start more than four years ago, a derived completion that has passed and is left empty, a registrar already admitted or deactivated, and no curriculum adopted for the invited sub-speciality (M04, M07, M09, M13, M15) | The story admits each registrar once, with dates that pass, into KGK's one adoption. | `states.md` |

## Reached only by address

Pages a role is admitted to, played in the story, that its menu and dashboard do not link to. The redesign should decide
whether each deserves a link. Since T376 (flow 12) her institution's record is linked from her Home's Your institution
card, and Entrustment decisions is in her menu under Reviews (F10), so neither is listed here. Since T379 (flow 13) the
staff export is linked from the header of the trainee profile, the committee review and the registrar's programme
page, and a former trainee's Export portfolio, My authorisations and My activities from her Home's card and menu, so
none of them is listed here.

| Page | Who is admitted but has no link | Steps |
|---|---|---|
| `/account/logout-confirm`, `/account/logout` | Everyone: only the error page's Sign out links to the confirmation address (on the replay no failure leads there, A.5.8), and nothing links to `/account/logout`; everywhere else the account row's Sign out posts to `/account/logout/submit` and signs out at once | A.4.7 |
| `/Error` | Everyone: on the replay (Development) no failure leads to it | A.5.8 |
| `/portfolio/authorisations` | Trainee: reached from Home's My authorisations card (its Open My authorisations; its STAR rows open the EPA page) and from an EPA page's Entrustment, not from the menu, which lights My progress on it (T355); a former trainee reaches it from Home's Your training record card (T379) | 4.39, 4.42, 5.8 |

## Endpoints

Routes Wombat.Web maps outside the router. A step names one in its `Route:` line where the visit is part of the journey.

| Endpoint | What it does | Steps |
|---|---|---|
| `/dashboard/switch/{role}` | Switches the acting role to another role the user holds, stored with the account, and says so once on the page it lands on (`?returnUrl=`, local only); a role not held writes nothing. The sidebar's "Switch to …" and "Change role" use it | 2.34, 3.5, 3.13, 3.15, 3.17, 3.26, 3.28, 3.33, 3.52, 4.5, 5.25, A.5.3 |
| `/account/login/submit` | The sign-in form's post | 5.15, 5.20, 5.28, 6.10 (every sign-in posts it) |
| `/account/logout/submit` | The sign-out forms' post (the account row's Sign out in the top bar and the phone menu's foot, and the Sign out page's): requires the antiforgery token, signs out, records a Logout, and lands on the sign-in page with "You have signed out." (T339) | 2.8, 2.9, 2.10, 2.18, 2.27, 2.34, A.4.7 |
| `/account/session-ended` | Where a tab goes, by a full page load, once its sign-in has ended (a role change, a completed programme, an erasure, a password change, a lock) | 2.31, 5.19, A.1.13, A.4.3, A.6.5 |
| `/account/data-rights/download/{id:guid}` | Downloads a completed data-rights export, to its data subject or a global Administrator | A.1.4, A.1.5 |
| `/account/sso-challenge/{providerKey}` | Starts an institutional sign-in | A.3.2 (no provider configured) |
| `/account/sso-callback` | Where the identity provider returns | A.3.3 (no sign-in in progress) |
| `/health` | The public health check, database included | A.6.10 |
| `/account/register/start` | The invitation mail's link: keeps the token in the register cookie (30 minutes) and answers 303 to `/account/register` with no query and `Cache-Control: no-store`, so no address the page shows holds the token (T373, S1, S2; T315). A link with no token clears the cookie | 1.8, 1.9, 1.10, 2.8, 2.9, 2.10, 2.11, 2.17, 2.18, 2.27 |
| `/account/register/submit` | The registration form's post: reads the token from the register cookie, and writes a refusal's codes and the two names back into it (T373, S1); a signed-in caller is refused first (M4) | Not named; every registration in 1.8, 1.10, 2.8–2.10, 2.18 and 2.27 posts it |
| `/account/forgot-password/submit` | The forgotten-password form's post: answers every address alike, "Check your email" in the one-time cookie, no sooner than 500 ms, and mails the reset link only to an account with a Wombat password it may use; five requests in 15 minutes from one client, then refused; three links an hour to one address from one network, and ten from all, then the same answer and no mail (T340, T414) | A.4.4 |
| `/account/reset-password/start` | The reset mail's link: keeps the code in the `__Host-` reset cookie (30 minutes) and answers 303 to `/account/reset-password` with no query and `Cache-Control: no-store` (T340, as the register link, T315) | A.4.4 |
| `/account/reset-password/submit` | The reset form's post: reads the code from the reset cookie; a refusal returns to the page; a link that no longer works shows "Reset link expired"; a reset changes the security stamp (the link is spent, every session ends), signs this browser out, and lands on the sign-in page with "Your password was reset." (T340) | Not named; A.4.4 posts it |
| `/account/change-password/submit` | The change-password form's post: a change lands on My account with "Password updated."; a refusal returns to the page; the fifth wrong current password locks the account, signs it out to the sign-in page (T339, E2) and mails its address (T411); an account already locked by someone else is refused on the page with the wait, and stays signed in | Not named; A.4.2 and A.4.6 post it |
| `/account/profile/submit` | My account's name form's post: saves the name, issues the sign-in cookie again so the top bar names the person as saved, and returns to My account with "Name saved." or the refusal | 2.41, A.1.8a, A.4.1, A.7.14 |
| `/account/external-logins/remove` | My account's Remove dialog's post: removes one institutional sign-in, asking for the password when the account has one, and never the last way in; a GET returns to My account (T339) | Not played: needs a linked institutional sign-in (see above) |
| `/account/link-external/submit` | Links an institutional identity to an account by its password | Not played: needs an identity provider (see above) |

## Journeys by role

Each job is phrased as the person's goal. Steps are in play order. Pages are the templates the steps visit, sign-in and
Home aside unless the job is about them. A person holding two roles (Dr Zulu, Dr Naidoo and Dr Botha are CommitteeMember
and Assessor) appears under each role for the jobs done in it.

### Administrator (the platform operator, `devadmin`)

| Job | Steps | Pages |
|---|---|---|
| See the platform at a glance: the database, mail and the scheduled jobs, and how many accounts | 1.1, 1.11, A.6.2 | `/account/login`, `/` |
| Confirm a College's record | 1.2, 1.3 | `/admin/colleges`, `/admin/colleges/{Id:int}` |
| Add a second national College, and correct a College's description | 6.1, 6.2 | `/admin/colleges`, `/admin/colleges/new`, `/admin/colleges/{Id:int}` |
| Give a College with no CollegeAdmin its first speciality and sub-speciality | 6.3, 6.4 | `/admin/colleges`, `/admin/colleges/{CollegeId:int}/specialities`, `/admin/colleges/{CollegeId:int}/specialities/new`, `/admin/specialities/{SpecialityId:int}/sub-specialities/new` |
| Read an entrustment ladder's rungs in order | 1.4 | `/admin/entrustment-scales`, `/admin/entrustment-scales/{Id:int}` |
| Create an entrustment scale, and add a level to it | 6.5, 6.6 | `/admin/entrustment-scales`, `/admin/entrustment-scales/new`, `/admin/entrustment-scales/{Id:int}` |
| Make a scale a sub-speciality's default | 6.7 | `/admin/colleges`, `/admin/colleges/{CollegeId:int}/specialities`, `/admin/specialities/{SpecialityId:int}/sub-specialities/{Id:int}` |
| Delete a scale, and be told what still uses it | 6.8 | `/admin/entrustment-scales` |
| Create an institution | 1.6 | `/admin/institutions`, `/admin/institutions/new`, `/admin/institutions/{Id:int}` |
| Keep an institution's record up to date | A.6.1 | `/admin/institutions`, `/admin/institutions/{Id:int}` |
| Invite the first person to run a College, and the first to run an institution | 1.5, 1.7, 1.11 | `/admin/invitations`, `/admin/invitations/new` |
| Remind assessors of work waiting on them, now | 3.32, A.2.8 | `/admin/jobs` |
| Run a scheduled job now and read what it did | A.2.4, A.2.6, A.2.9 | `/admin/jobs` |
| Pause a scheduled job and resume it | A.2.2 | `/admin/jobs` |
| See every scheduled job and its run history | A.2.1, A.2.10 | `/admin/jobs`, `/admin/jobs/runs` |
| Read the audit trail across institutions, payloads included | 3.57 | `/admin/audit`, `/admin/audit/{Id:guid}` |
| Rebuild every trainee's curriculum progress from their evidence | 6.38 | `/admin/curricula`, `/admin/curriculum-progress` |
| Approve a registrar's request to erase their data | A.1.12 | `/admin/data-rights`, `/admin/data-rights/{Id:guid}` |
| Look at my own account | A.6.9 | `/admin/users`, `/admin/users/{UserId}` |
| Find no System page: the menu offers nothing unbuilt | A.5.13 | `/` |
| Do the platform's work on a phone | A.7.11 | `/`, `/admin/jobs`, `/admin/jobs/runs`, `/admin/institutions` |

### CollegeAdmin (Dr Anton Kruger, CPSA)

| Job | Steps | Pages |
|---|---|---|
| Accept my invitation to run the College's catalogue | 1.8 | `/account/register/start`, `/account/register`, `/` |
| Check my College's specialities, sub-specialities and their default ladder, on its tree | 1.12, 1.13, 1.14 | `/admin/specialities`, `/admin/colleges/{CollegeId:int}/specialities`, `/admin/specialities/{SpecialityId:int}/sub-specialities` (typed: it lands on the tree), `/admin/specialities/{SpecialityId:int}/sub-specialities/{Id:int}` |
| Check the national EPAs | 1.16 | `/admin/epas` |
| Check a curriculum version and its items' targets | 1.17, 1.18 | `/admin/curricula`, `/admin/curricula/{Id:int}/items` |
| Read the entrustment ladders | 1.15 | `/admin/entrustment-scales` |
| Find which pages are the Administrator's: a scale's own page and the College's own record | 6.10 | `/admin/colleges/{Id:int}`, `/admin/entrustment-scales/new`, `/access-denied` |
| Correct a speciality's description | 6.11 | `/admin/specialities`, `/admin/colleges/{CollegeId:int}/specialities`, `/admin/colleges/{CollegeId:int}/specialities/{Id:int}` |
| Add a sub-speciality, with its default ladder chosen at create | 6.12 | `/admin/colleges/{CollegeId:int}/specialities`, `/admin/specialities/{SpecialityId:int}/sub-specialities/new`, `/admin/specialities/{SpecialityId:int}/sub-specialities/{Id:int}` |
| Start a curriculum for a new sub-speciality and hold it back from adoption | 6.13 | `/admin/curricula`, `/admin/curricula/new`, `/admin/curricula/{Id:int}`, `/admin/curricula/{Id:int}/items` |
| Correct an EPA's wording | 6.14 | `/admin/epas`, `/admin/epas/{Id:int}` |
| Draft an activity type for a College discipline, and read the College's instruments as their author, the two its releases write for their words alone (T334, T407), and see what the College could copy (T420) | 6.14a | `/admin/activity-types`, `/admin/activity-types/new`, `/admin/activity-types/{ActivityTypeId:int}` |
| Take an EPA out of use while the College revises it, then restore it | 6.17, 6.23 | `/admin/epas`, `/admin/epas/{Id:int}`, `/admin/curricula`, `/admin/curricula/{Id:int}/items` |
| Add a new national EPA | 6.28 | `/admin/epas`, `/admin/epas/new`, `/admin/epas/{Id:int}` |
| Publish a new curriculum version: clone the current one, change its items, release it | 6.29, 6.30, 6.31 | `/admin/curricula`, `/admin/curricula/{Id:int}`, `/admin/curricula/{Id:int}/items`, `/admin/curricula/{Id:int}/items/new`, `/admin/curricula/{Id:int}/items/{ItemId:int}` |
| Keep the catalogue on a phone | A.7.10 | `/`, `/admin/epas`, `/admin/curricula`, `/admin/curricula/{Id:int}/items`, `/admin/curricula/{Id:int}/items/{ItemId:int}` |

### InstitutionalAdmin (Prof Nolwazi Mbatha, KGK)

| Job | Steps | Pages |
|---|---|---|
| Accept my invitation to run my institution | 1.10 | `/account/register/start`, `/account/register`, `/` |
| Adopt the College's curriculum so that we can admit registrars, under Curricula's Open for adoption | 1.19, 1.20, 1.21 | `/admin/curricula`, `/admin/epas`, `/admin/adoptions` (typed: it lands on Curricula), `/admin/curricula/{Id:int}/items`, `/` |
| Adopt a newer curriculum version, under Curricula's Open for adoption | 6.32 | `/admin/curricula` |
| Read the entrustment ladders | 1.22, 6.9 | `/admin/entrustment-scales` |
| Keep my institution's own record, and nobody else's | 1.23, A.5.5, A.6.3 | `/`, `/admin/institutions/{Id:int}`, `/admin/institutions/new`, `/access-denied`, `/admin/users/{UserId}` |
| Check the College's assessment instruments | 1.24, 1.25 | `/admin/activity-types`, `/admin/activity-types/{ActivityTypeId:int}` |
| Build and publish an activity type of our own, a field shown only when another holds a value | 1.26, 1.27, 1.27b, 1.28, 1.29, 1.30, 1.31 | `/admin/activity-types`, `/admin/activity-types/new`, `/admin/activity-types/{ActivityTypeId:int}` |
| Start a type from one we already publish, and repeat a section instead of typing it again | 1.27c, 1.32 | `/admin/activity-types`, `/admin/activity-types/new`, `/admin/activity-types/{ActivityTypeId:int}` |
| Invite staff, each with the right role and scope | 2.1, 2.2, 2.3, 2.4, 2.5, 2.6, 2.7 | `/admin/invitations`, `/admin/invitations/new` |
| Invite registrars, replace a mistyped invitation, and resend one whose email was lost | 2.16, 2.17, 2.26 | `/admin/invitations`, `/admin/invitations/new`, `/account/register/start`, `/account/register` |
| Review my institution's users, and my own account | 2.12, 2.28, 2.44 | `/admin/invitations`, `/admin/invitations/new`, `/admin/users`, `/admin/users/{UserId}`, `/` |
| Give a consultant a second role | 2.13 | `/admin/users`, `/admin/users/{UserId}` |
| Record each assessor's training status, on their page | 2.14, 2.15 | `/admin/assessors`, `/admin/users/{UserId}`, `/admin/assessors/edit` |
| Admit registrars to the curriculum, with their programme dates | 2.28, 2.29, 2.30 | `/admin/trainees`, `/admin/trainees/admit`, `/admin/trainees/edit` |
| Record a registrar's maternity or long sick leave, which moves the expected completion, and remove it | 2.30 | `/admin/trainees`, `/admin/trainees/edit` |
| Form the review panel, which decides every EPA | 2.20, 2.21, 2.22, 2.24 | `/committee/panels`, `/committee/panels/new`, `/committee/panels/{PanelId:int}` |
| See which reviews are open before the panel | 4.13 | `/committee/panels`, `/committee/panels/{PanelId:int}` |
| Read my institution's audit trail | 3.55, 3.56, 4.38 | `/admin/audit`, `/admin/audit/{Id:guid}` |
| See what the committee must decide this period, and what is scheduled | 4.2, 4.12, 4.34 | `/committee/decisions-due`, `/committee/reviews/new`, `/committee/reviews` |
| Read a decided review before the chair ratifies it | 4.26 | `/committee/reviews`, `/committee/reviews/{ReviewId:int}` |
| Read the STARs the committee issued, and download a certificate | 4.35, 5.7 | `/`, `/admin/entrustment-decisions` |
| Export a registrar's portfolio | 5.10, 5.11 | `/admin/trainees`, `/admin/trainees/edit`, `/portfolio/export/{TraineeUserId}` |
| Record a registrar's graduation | 5.16, 5.17 | `/admin/trainees`, `/admin/trainees/edit`, `/admin/users`, `/admin/users/{UserId}` |
| Record a registrar leaving the programme | 5.27 | `/admin/trainees`, `/admin/trainees/edit` |
| See an EPA the College has paused, and a graduate's STARs on it | 6.22 | `/admin/epas`, `/admin/curricula`, `/admin/curricula/{Id:int}/items`, `/admin/entrustment-decisions` |
| Add an EPA and a curriculum item of our own | 6.25, 6.26, 6.33 | `/admin/epas`, `/admin/epas/new`, `/admin/epas/{Id:int}`, `/admin/curricula`, `/admin/curricula/{Id:int}/items`, `/admin/curricula/{Id:int}/items/new` |
| Move a registrar to a new curriculum version | 6.34, 6.36 | `/admin/trainees`, `/admin/trainees/edit` |
| See what a registrar's erasure left | A.1.14 | `/admin/users`, `/admin/trainees`, `/committee/reviews`, `/committee/reviews/{ReviewId:int}` |
| Check our SSO group mappings | A.3.1 | `/admin/sso/group-mappings` |
| Reset a registrar's password | A.4.5 | `/admin/users`, `/admin/users/{UserId}` |
| Lock a consultant out, and let him back in | A.6.4, A.6.7 | `/admin/users`, `/admin/users/{UserId}` |
| Find the Administrator's pages closed to me | A.5.2 | `/admin/institutions`, `/admin/jobs`, `/access-denied` |
| Do my administration on a phone, and check its contrast | A.7.9, A.7.14 | `/`, `/admin/users`, `/admin/users/{UserId}`, `/admin/trainees`, `/admin/trainees/edit`, `/admin/activity-types/{ActivityTypeId:int}`, `/account/login`, `/account/profile`, `/account/profile/submit`, `/account/change-password`, `/committee/reviews`, `/committee/reviews/{ReviewId:int}` |

### SpecialityAdmin (Dr Refilwe Mokoena, Paediatrics)

| Job | Steps | Pages |
|---|---|---|
| Accept my invitation | 2.10 | `/account/register/start`, `/account/register`, `/` |
| Add a consultant to my programme's review panel | 2.23 | `/committee/panels`, `/committee/panels/{PanelId:int}` |
| Read my programme's dashboard: what waits for an assessor, the registrars, the targets by EPA | 2.38, 3.53, 4.3 | `/` |
| See which requests wait for an assessor, filter them by assessor and how overdue | 3.54c | `/programme/waiting` |
| See what the committee must decide in my speciality | 4.3 | `/committee/decisions-due` |
| Schedule a registrar's review from what is due | 4.9 | `/committee/decisions-due`, `/committee/reviews/new`, `/committee/reviews/{ReviewId:int}` |
| Revoke a STAR issued in error | 4.36 | `/admin/entrustment-decisions` |
| Find Programme trainees, Waiting for assessors and Entrustment decisions in my menu, and no STAR review queue | 3.53, A.5.12 | `/` |
| Review my account | 2.41 | `/account/profile` |
| Do my programme's work on a phone | A.7.7 | `/`, `/committee/panels`, `/committee/decisions-due`, `/admin/entrustment-decisions` |

### SubSpecialityAdmin (Dr Kabelo Sithole, Paediatrics)

| Job | Steps | Pages |
|---|---|---|
| Accept my invitation | 2.10 | `/account/register/start`, `/account/register`, `/` |
| See which panels I may create | 2.25 | `/committee/panels`, `/committee/panels/new` |
| Read my sub-speciality's dashboard: what waits for an assessor, the registrars, the targets by EPA | 2.38, 3.54, 4.4 | `/` |
| See what the committee must decide in my sub-speciality | 4.4 | `/committee/decisions-due` |
| Schedule a registrar's review from what is due | 4.10 | `/committee/decisions-due`, `/committee/reviews/new`, `/committee/reviews/{ReviewId:int}` |
| Find a revoked STAR and what must be decided again | 4.37 | `/admin/entrustment-decisions`, `/committee/decisions-due` |
| Review my account | 2.41 | `/account/profile` |
| Do my work on a phone | A.7.8 | `/`, `/committee/reviews`, `/committee/decisions-due` |

### Coordinator (Mr Pieter Smit, KGK)

| Job | Steps | Pages |
|---|---|---|
| Accept my invitation | 2.8, 2.11 | `/account/register/start`, `/account/register`, `/`, `/account/logout/submit`, `/account/login` |
| Learn what my dashboard offers, and which pages are not mine | 2.32 | `/`, `/admin/invitations`, `/committee/panels`, `/committee/panels/new`, `/access-denied` |
| See which requests wait for an assessor, and which are overdue | 3.30, 3.31, A.5.10 | `/`, `/programme/waiting` |
| Send an assessor a reminder about one waiting request | 3.31 | `/programme/waiting`, `/not-found` |
| Find that a reminder cannot reach a deactivated assessor, or one with no address | A.5.15 | `/programme/waiting`, `/admin/users/{UserId}` |
| See which current registrars have filed nothing in 30 days | 2.32, 3.30, A.5.16 | `/`, `/programme/trainees` |
| Set up an MSF questionnaire and a campaign for a registrar | 3.34, 3.35 | `/msf/campaigns`, `/msf/campaigns/new`, `/msf/campaigns/{CampaignId:int}` |
| Invite the respondents, and fix one added under the wrong group | 3.36 | `/msf/campaigns/{CampaignId:int}` |
| Open a campaign, and resend a link that was not delivered | 3.37, 3.43 | `/msf/campaigns/{CampaignId:int}` |
| Withdraw a campaign started in error | 3.38 | `/msf/campaigns/new`, `/msf/campaigns/{CampaignId:int}`, `/msf/campaigns` |
| Read an MSF report, close the campaign and release it to the registrar | 3.41, 3.44, 3.46 | `/msf/campaigns`, `/msf/reports/{CampaignId:int}`, `/msf/campaigns/{CampaignId:int}` |
| See which registrars the programme's MSF has covered | 3.49 | `/msf/campaigns`, `/msf/coverage` |
| See what the committee must decide this period | 4.1, 5.1 | `/`, `/committee/decisions-due` |
| Schedule the annual reviews, and be stopped from a second for the same period | 4.6, 4.7, 4.8 | `/committee/reviews`, `/committee/reviews/new`, `/committee/reviews/{ReviewId:int}` |
| Read the ratified schedule and a review's outcome | 4.33 | `/committee/reviews`, `/committee/reviews/{ReviewId:int}` |
| Schedule a formative check-in | 4.49, A.1.10 | `/committee/reviews`, `/committee/reviews/new`, `/committee/reviews/{ReviewId:int}`, `/committee/decisions-due` |
| Schedule a registrar's pre-graduation review | 5.2 | `/committee/decisions-due`, `/committee/reviews/new`, `/committee/reviews/{ReviewId:int}` |
| Reproduce a registrar's portfolio export | 5.12 | `/committee/reviews`, `/committee/reviews/{ReviewId:int}`, `/portfolio/export/{TraineeUserId}` |
| Check that an ended programme cannot be put before the panel | 5.29 | `/committee/reviews`, `/committee/reviews/new` |
| Decide a registrar's data-rights request: approve an export, reject a correction | A.1.3, A.1.8, A.5.7 | `/admin/data-rights`, `/admin/data-rights/{Id:guid}` |
| Carry an approved correction through: record what was corrected, then complete the request | A.1.8a | `/admin/data-rights`, `/admin/data-rights/{Id:guid}` |
| Find that I cannot download a registrar's data export | A.1.4 | `/account/data-rights/download/{id:guid}` |
| Stop, then restart, my reminder emails | A.2.3, A.2.5 | `/account/data-rights` |
| Sign out, and come back to the page I asked for | A.4.7 | `/account/logout-confirm`, `/`, `/account/logout`, `/account/logout/submit`, `/account/login`, `/msf/campaigns` |
| Review my account | 2.41 | `/account/profile` |
| Do my work on a phone | A.7.5, A.7.8a | `/`, `/msf/campaigns`, `/msf/campaigns/{CampaignId:int}`, `/committee/decisions-due`, `/admin/data-rights`, `/programme/waiting` |

### CommitteeMember (Dr Thandi Zulu, chair; Dr David Naidoo, Dr Sarah Botha; Dr John van Rensburg, external)

| Job | Steps | Pages |
|---|---|---|
| Accept my invitation | 2.10 | `/account/register/start`, `/account/register`, `/` |
| See how the programme's registrars stand against this period's targets | 2.33, 2.35, 2.37, 3.52 | `/account/login`, `/`, `/committee/panels` |
| See which registrars are short on one EPA, and how far | 3.54a | `/`, `/programme/trainees` |
| Read one registrar's progress, standing and trajectories, and what waits for an assessor | 3.54b | `/programme/trainees`, `/programme/trainees/{ProfileId:int}` |
| Find that another institution's registrar, or an erased one, is no page at all | A.5.14 | `/programme/trainees/{ProfileId:int}` |
| Switch between my committee and assessor dashboards, to rate and back | 2.34, 3.13, 3.33, 3.52 | `/`, `/dashboard/switch/{role}`, `/account/logout/submit`, `/account/login` |
| Check who sits on my panel | 4.14 | `/committee/panels` |
| Find that scheduling is not mine | 4.5 | `/committee/decisions-due`, `/access-denied` |
| List my panel's reviews and open one | 4.11 | `/committee/reviews`, `/committee/reviews/{ReviewId:int}` |
| (Chair) Read a registrar's evidence, standing and MSF before the sitting | 4.15, 5.3 | `/committee/reviews`, `/committee/reviews/{ReviewId:int}` |
| (Chair) Start a review and stage STARs on its evidence, reading an item from the snapshot and coming back by its return link | 4.16, 4.17, 4.18, 4.19, 4.20, 4.28, 5.3, 5.4 | `/committee/reviews/{ReviewId:int}`, `/activities/{ActivityId:int}` |
| (Chair) Say, once, why the EPAs left unstaged were not decided (D53: no deferral; each reads "Not decided at this sitting") | 4.25, 4.29, 4.30, 4.31, 4.32 | `/committee/reviews/{ReviewId:int}` |
| (Chair) Record the committee's decision with a quorum present | 4.23, 4.24, 4.25, 4.29, 4.30, 4.31, 4.32, 5.5 | `/committee/reviews/{ReviewId:int}` |
| (Chair) Ratify the decision and issue the STARs | 4.27, 4.29, 4.30, 4.31, 4.32, 5.6 | `/committee/reviews/{ReviewId:int}` |
| (Member) Follow a sitting without the chair's controls, keeping up by Refresh | 4.22, 4.44 | `/committee/reviews`, `/committee/reviews/{ReviewId:int}` |
| (External member) See the appeal I may hear | 4.45 | `/committee/reviews`, `/committee/reviews/{ReviewId:int}` |
| (Chair) Resolve an appeal, with a quorum for the replacement decision | 4.46, 4.47 | `/committee/reviews/{ReviewId:int}` |
| (Chair) Hold and close a formative check-in | 4.50 | `/committee/reviews/{ReviewId:int}` |
| Find Programme trainees in my menu, and no Waiting for assessors | 3.52, A.5.11 | `/` |
| Review and correct my account | 2.41, A.4.1 | `/account/profile`, `/account/profile/submit` |
| Read a review on a phone, and with a screen reader | A.7.6, A.7.13 | `/`, `/committee/reviews`, `/committee/reviews/{ReviewId:int}` |
| Read Programme trainees and a registrar's page on a phone and a tablet | A.7.8a | `/programme/trainees`, `/programme/trainees/{ProfileId:int}` |

### Assessor (Dr Mohammed Patel, Dr Fatima Khumalo; and Dr Zulu, Dr Naidoo and Dr Botha as assessors)

| Job | Steps | Pages |
|---|---|---|
| Accept my invitation, getting the password rules right | 2.9, 2.10 | `/account/register/start`, `/account/register`, `/`, `/account/logout/submit`, `/account/login` |
| See my empty assessor dashboard on first sign-in | 2.36 | `/account/login`, `/` |
| Rate a Mini-CEX a registrar sent me | 3.5, 3.13, 3.26, 3.33, 5.25 | `/dashboard/switch/{role}`, `/`, `/activities/inbox`, `/activities/{ActivityId:int}` |
| Rate the other WBAs sent to me: a DOPS, a CBD, a CCA, a direct observation | 3.24, 3.26, 3.28 | `/`, `/dashboard/switch/{role}`, `/activities/inbox`, `/activities/{ActivityId:int}` |
| Be kept out of a request that does not name me | 3.4 | `/activities/inbox`, `/activities/{ActivityId:int}` |
| Decline a request that is not mine to rate, saying why | 3.11 | `/activities/inbox`, `/activities/{ActivityId:int}` |
| Return a reflection for more detail, then record the discussion | 3.15, 3.17 | `/dashboard/switch/{role}`, `/`, `/activities/inbox`, `/activities/{ActivityId:int}` |
| Complete an assessment on an EPA the College has paused | 6.18 | `/activities/inbox`, `/activities/{ActivityId:int}` |
| Read my assessor dashboard: what waits for me and what I decided | 3.33, 3.51 | `/`, `/dashboard/switch/{role}`, `/activities/inbox` |
| Find no Recent activities: it was dropped | 3.51, A.5.9 | `/` |
| Change my password, and have my other session end | A.4.2, A.4.3 | `/account/profile`, `/account/change-password`, `/account/session-ended`, `/account/login`, `/activities/inbox` |
| Be locked out, and sign in again once reactivated | A.6.5, A.6.8 | `/account/session-ended`, `/account/login`, `/` |
| Complete an assessment on my phone | A.7.2 | `/activities/inbox`, `/activities/{ActivityId:int}` |
| Review my account | 2.41 | `/account/profile` |

### Trainee (Dr Molefe to Step 5.17; Dr Dlamini, Dr du Plessis, Dr Mahlangu and Dr Ndlovu)

| Job | Steps | Pages |
|---|---|---|
| Sign in again as a Trainee once I am admitted | 2.31 | `/`, `/account/session-ended`, `/account/login` |
| See my targets, training year and minimum levels | 2.39, 2.40 | `/account/login`, `/`, `/portfolio/progress` |
| See which instruments I may file, on which EPAs, and whom I may name | 2.42, 2.43, 3.23 | `/activities/new` |
| Review my account | 2.41 | `/account/profile` |
| Ask a consultant for a Mini-CEX: save a draft, then submit it | 3.1, 3.2, 3.3 | `/`, `/activities/new`, `/activities/mine`, `/activities/{ActivityId:int}` |
| Ask for the other WBAs: a CBD, a DOPS, a CCA, a direct observation | 3.21, 3.23, 3.25, 3.27, 3.29 | `/activities/new`, `/activities/{ActivityId:int}`, `/activities/mine` |
| File an encounter on the right date: a future day and a day before my programme are refused, and a late filing is warned about | 3.8, 3.9, 3.10 | `/activities/new`, `/activities/{ActivityId:int}` |
| File an encounter again after the assessor declined it | 3.12 | `/`, `/activities/{ActivityId:int}`, `/activities/new` |
| Submit a reflection, and submit it again when it is returned | 3.14, 3.16 | `/activities/new`, `/`, `/activities/inbox`, `/activities/{ActivityId:int}` |
| Log a teaching session I gave | 3.18, 3.18b, 3.19 | `/activities/new`, `/activities/{ActivityId:int}` |
| Ask for a portfolio review | 3.22 | `/activities/new`, `/activities/{ActivityId:int}` |
| Abandon a draft started on the wrong instrument | 3.20 | `/activities/new`, `/activities/{ActivityId:int}`, `/activities/mine` |
| Follow my activities and what each credited | 3.6, 3.48 | `/activities/mine`, `/activities/{ActivityId:int}`, `/portfolio/progress/{EpaId:int}` |
| See my progress against this period's targets, and each EPA's own page: its count, level, STAR, chart and activities | 3.7, 3.48, 5.15, 5.26 | `/portfolio/progress`, `/portfolio/progress/{EpaId:int}` |
| Read my dashboard | 3.50 | `/` |
| Read my released MSF report | 3.47 | `/msf/my-reports`, `/msf/my-reports/{CampaignId:int}` |
| Read my STARs and download a certificate | 4.39, 4.42, 5.8 | `/`, `/portfolio/authorisations` |
| Read my standing against the College's exit levels | 4.40 | `/portfolio/progress` |
| Read my committee review and its outcome | 4.41, 4.42, 4.48, 4.51, 5.8 | `/committee/my-reviews`, `/committee/my-reviews/{ReviewId:int}`, `/committee/reviews/{ReviewId:int}`, `/access-denied` |
| Appeal a committee decision | 4.43 | `/committee/my-reviews`, `/committee/my-reviews/{ReviewId:int}` |
| Export my portfolio | 5.9 | `/portfolio/export` |
| Leave the programme part-way: an encounter after my last day stops counting, and I keep my record | 5.24, 5.26, 5.28, 6.41 | `/activities/new`, `/activities/{ActivityId:int}`, `/portfolio/progress`, `/`, `/activities/mine` |
| See an EPA paused and restored in my progress and pickers | 6.15, 6.16, 6.19, 6.20, 6.24 | `/portfolio/progress`, `/portfolio/progress/{EpaId:int}`, `/activities/new`, `/activities/{ActivityId:int}`, `/activities/mine` |
| See my institution's own EPA among my targets | 6.27 | `/portfolio/progress`, `/portfolio/progress/{EpaId:int}`, `/activities/new` |
| Read my progress after moving to a new curriculum version | 6.35, 6.37, 6.39 | `/portfolio/progress`, `/activities/new` |
| Read my data rights, ask for and download a copy of my data, and verify its summary | A.1.1, A.1.2, A.1.5 | `/`, `/account/data-rights`, `/account/data-rights/download/{id:guid}`, `/portfolio/verify` |
| Ask for access and withdraw it; ask for a correction and read the decision | A.1.6, A.1.7, A.1.9 | `/account/data-rights` |
| Correct my name on My account, and have a correction request carried through and read it Completed | A.1.8a, A.1.9 | `/account/profile`, `/account/profile/submit`, `/account/data-rights` |
| Ask for my personal data to be erased | A.1.11, A.1.13 | `/account/data-rights`, `/account/session-ended`, `/account/login` |
| Leave a draft and a request waiting, and be reminded | A.2.7 | `/activities/new`, `/activities/{ActivityId:int}`, `/activities/mine` |
| Sign in with a password an administrator set, and choose my own | A.4.6 | `/account/login`, `/`, `/account/profile`, `/account/change-password` |
| Meet the pages that are not mine: an administrator's page, another's activity, a forged switch, an unknown address, the error page | A.5.1, A.5.3, A.5.4, A.5.6, A.5.8 | `/admin/users`, `/admin/jobs`, `/access-denied`, `/dashboard/switch/{role}`, `/not-found`, `/account/login`, `/activities/{ActivityId:int}`, `/Error` |
| Name an assessor when one is locked out | A.6.6 | `/activities/new` |
| File an assessment with the keyboard alone, and use my pages on a phone | A.7.1, A.7.3 | `/activities/new`, `/activities/{ActivityId:int}`, `/`, `/portfolio/progress`, `/portfolio/progress/{EpaId:int}`, `/activities/mine`, `/account/data-rights` |

### PendingTrainee (each registrar between registration and admission)

| Job | Steps | Pages |
|---|---|---|
| Register from my invitation and wait to be admitted | 2.18, 2.27 | `/account/register/start`, `/account/register`, `/`, `/account/logout/submit`, `/account/login` |
| See what I can do before admission | 2.19 | `/`, `/account/profile`, `/activities/mine`, `/activities/new`, `/portfolio/progress`, `/access-denied` |

### Former trainee (Dr Lerato Molefe after Step 5.17: no role, a trainee record)

| Job | Steps | Pages |
|---|---|---|
| Be emailed that my programme is complete | 5.18 | None: the email is read in the SMTP sink |
| Be signed out when my programme is marked complete, and told why | 5.19 | `/portfolio/progress`, `/account/session-ended`, `/account/login` |
| Read my read-only record of the programme | 5.20, 6.21, 6.40 | `/account/login`, `/account/login/submit`, `/portfolio/progress`, `/portfolio/progress/{EpaId:int}` |
| See what Home and the menu offer me now: the end and its day, and the record's four pages (Home's FormerTraineeRecordCard) | 5.21, 5.28, A.1.6, A.4.6 | `/` |
| Find the pages that still need the Trainee role, and keep my STAR certificates | 5.22 | `/committee/my-reviews`, `/portfolio/authorisations`, `/msf/my-reports`, `/access-denied`, `/activities/new` |
| Export my portfolio as a graduate, from my menu or Home's card, and check it verifies | 5.23 | `/`, `/portfolio/export`, `/portfolio/verify` |
| Read my record on a phone | A.7.4 | `/`, `/portfolio/progress` |

### Anonymous visitor

| Job | Steps | Pages |
|---|---|---|
| (Invitee) Register from the link in my invitation | 1.8, 1.10, 2.8, 2.9, 2.10, 2.18, 2.27 | `/account/register/start`, `/account/register`, `/`, `/account/logout/submit`, `/account/login` |
| (Invitee) Open a link that was used, revoked or replaced | 1.9, 2.11, 2.17, 2.27 | `/account/register/start`, `/account/register` |
| (MSF respondent) Give anonymous feedback on a registrar from my emailed link | 3.39, 3.42 | `/msf/respond` |
| (MSF respondent) Open my link after I answered, or after the campaign closed | 3.40, 3.45 | `/msf/respond` |
| (Verifier) Check that a portfolio PDF or a STAR certificate is one Wombat produced, read whether the STAR is still in force, and spot a tampered copy | 5.13, 5.14, 5.14a, A.7.12 | `/portfolio/verify` |
| (Anyone) Look for an institutional sign-in, and open its pages with none in progress | A.3.2, A.3.3 | `/account/login`, `/account/sso-challenge/{providerKey}`, `/account/sso-callback`, `/account/link-external` |
| (Anyone) Get back in after forgetting my password | A.4.4 | `/account/login`, `/account/forgot-password`, `/account/forgot-password/submit`, `/account/reset-password/start`, `/account/reset-password`, `/account/reset-password/submit` |
| (Anyone) Sign in and verify on a phone | A.7.12 | `/account/login`, `/account/forgot-password`, `/portfolio/verify` |
| (Uptime monitor) Check that the service and its database are up | A.6.10 | `/health` |
