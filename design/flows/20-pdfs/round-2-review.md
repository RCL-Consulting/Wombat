# Flow 20 · round 2 · the merged review

Three Sonnet reviews of round 2's 58 boards (`round-2/`, `f7f3670d`), 2026-11-30:
`round-2-review-code.md` (code and data: 1 M, 14 S, 14 N, 3 Q; every record value on the boards checked right),
`round-2-review-cast.md` (readers, words, runbook: 5 M, 17 S, 12 N, 5 Q; T1–T27 judged),
`round-2-review-ds.md` (design system and print: 1 M, 6 S, 9 N, 3 Q; all 48 sheets rendered headless).
Each file holds its own S and N rows; this file merges the musts and the questions, and numbers them for the operator.

## Musts (fixed in round 3)

| # | From | Must |
|---|---|---|
| M1 | cast M1 | The file states the present with no day ("In force (15)", "is in training year 3", "Under appeal"). Every present-tense state gets an "as on ‹day›". |
| M2 | cast M2 | The MSF lead "no single response is shown" is false: comments print one by one. |
| M3 | cast M3 | The IdsNote's "names people by user ids" sits in a PDF that names them; V01–V03 say "issued the portfolio" for a certificate or summary; X02 names an institution the file lacks. |
| M4 | code M1 = cast M4 | Spec 2's "the 5.9–5.12 file differs only on page 1" is untrue: while the programme runs, section 3's paragraph differs (`EpaProgressSectionComponent.cs:77`) and unmet current lines gain "n more by ‹day›" (`:222–243`), so breaks move. |
| M5 | cast M5 | A.1.5's Expect needs a Verify action its Do lacks; the boards draw 6 activities and 18 moves where the 08:44 file had 5 and 15. |
| M6 | ds M1 | The commands box uses `--font-mono` (Consolas): not on Ubuntu, not shippable, so QuestPDF falls back to a host font and same-bytes breaks. Embed Source Code Pro Regular (OFL); add it to the spike. |

**Round 1's M3 traced** (code S): Molefe's programme was completed at 08:07:29, after the 5.9–5.12 exports, so today's
render differs from the recorded `38b005f2` because the record changed. Same-bytes holds; T23's premise was wrong.

## Questions for the operator (Q14–Q23), each with a recommendation

**Answered 2026-12-01: Q14–Q23 and the T1–T27 verdict all taken as recommended ("yes").**

| # | From | Question | Recommendation |
|---|---|---|---|
| Q14 | ds Q1 | Print floor | Footer 8 → 9 pt; its verify address and the key labels in `--text-color`. |
| Q15 | ds Q2 | Rules on a photocopy (`--border-color` 1.30:1, `--header-bg` 1.11:1) | Row separators 0.5 pt `--input-border`; the header band also gets its 1 pt rule (kept). |
| Q16 | ds Q3 = cast Q5 | Verify of a certificate not in force shows a green success | Keep the success (the file is genuine) and add a warning alert with the status now, its first sentence bold. |
| Q17 | cast Q1 | The Active box | Add "Later changes are not shown here; check the file to see its status now." inside it. |
| Q18 | cast Q2 | T23, the "same file" sentence | Decide now: delete it; section 3 prints the export's day. |
| Q19 | cast Q3 | The portfolio's "Issued by" | Keep "Issued by" (Q6: the institution issues it); the reviewer's "Record held by" rejected. |
| Q20 | cast Q4 | Du Plessis's boards U01–U04 | Label them Illustration: no step exports his portfolio. |
| Q21 | code Q1 | Progress per EPA's "today" | Read and print against the export's last day (`AsOf`), not the render day. |
| Q22 | code Q2 | Formative check-ins in section 2 | No: `CommitteeReview.Close` stamps them ratified, but they decide nothing. |
| Q23 | code Q3 | Which scale the title page names when items pin different scales | The sub-speciality's default, and one key per scale printed. |

## T1–T27 (cast's verdict)

Accept unchanged: T1, T4, T5, T6 (key extended to activity cards), T8–T11, T14, T15, T20, T22, T24, T27.
Change as `round-2-review-cast.md` says: T2, T3, T7 (add a STAR column), T12, T13, T16, T17, T18, T19, T21 (drop
"Active" from the title), T23 (Q18), T25 (attendee order), T26.

## Build notes carried (from the S rows)

- QuestPDF has no keep-with-next: "ShowEntire on the end box with the trail's last rows" is reworded for the build.
- No rounded box with a different left rule; the status box's height varies by state (ds S2).
- Uppercase and tabular figures are CSS-only as written (ds S6); the mark at 10 pt needs a 300 dpi check (ds S4).
- "Nothing recorded yet" is wrong for finished activities; "Export request" is wrong for an Access request.
- The STAR status words live in Web and move to Application.
- X07a and X05 clip under `overflow:hidden` (ds S1).
