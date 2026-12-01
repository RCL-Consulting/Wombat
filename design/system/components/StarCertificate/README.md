# StarCertificate

A STAR's certificate (`src/Wombat.Infrastructure/Reporting/EntrustmentCertificatePdfService.cs`, its words
`CertificateWords` and data `CertificateData` in the same file; the page `Document/CertificateFrame.cs`; the shared STAR
words `Wombat.Application/Features/EntrustmentDecisions/StarWording.cs`; the download
`Wombat.Application/Features/EntrustmentDecisions/DownloadEntrustmentCertificate.cs`; the status on a day
`EntrustmentDecision.EffectiveStatusOn`): **one Statement of Awarded Responsibility on one page, in the state it is in on
the day it is downloaded, saying how to check it.** Flow 20 (T405 with T310, 2026-12-01, `9eb68678`; boards R3-C01 to C07,
X07c, G06 to G11; lane C, the sweep's `00152fc0`, the fix pass's CR-2) redrew it. Until then it named the trainee's
current institution as the issuer, whatever panel issued it (T310), printed no state, and was not recorded, so Verify
could not answer for it.

## Who downloads it

The trainee and a former trainee from My authorisations (MyAuthorisations), staff from the STAR register (StarRegister),
each a Download that runs `DownloadEntrustmentCertificateCommand` with the South African day. **Each download is recorded**
(`PortfolioExports`, kind StarCertificate, the STAR, the trainee, the downloader), so Verify answers "Certificate
verified." and the STAR's status now (VerifyExport). The file is `star-certificate-‹EPA›-‹STAR›-‹hash 8›.pdf`
("star-certificate-PAED-010-2-1379c444.pdf").

## The page (`CertificateFrame`: A4, 45 pt top and bottom, 50 pt at the sides, no running header, PdfFrame's footer)

- **The issuer** (`Issuer`, 14/18 600 primary): **the institution of the panel that issued the STAR** (T310), never the
  trainee's programme.
- **"Statement of Awarded Responsibility"** (`CertTitle`, 20/24 700 primary), then "STAR #5" muted.
- **The status box**, kept whole: square, a 1 pt `InputBorder` edge on top, right and bottom, a 2 pt bar in the state's
  colour as its left edge; padding 9 × 12. Its word line 14/18 in the state's colour, the word Bold and the rest Regular;
  then its lines, 10/14, 3 pt apart. By the status **on the day of the download** (an Active STAR past its expiry reads
  Expired before the job marks it):

  | Status | Colour | Word line | Lines |
  |---|---|---|---|
  | Active, no expiry (C01) | `Success` | "Active" | "In force from 2026-12-01, with no expiry, as issued." · "Later changes are not shown here; check the file to see its status now." |
  | Active, with an expiry (C02) | `Success` | "Active" | "In force from 2026-12-01 until 2026-12-21, its last day, as issued." · the same second line |
  | Superseded (C03) | `Warning` | "**Superseded** · no longer in force" | "Superseded by STAR #18, issued 2026-12-01: PAED-010 at level 5, at committee review #7." ("Superseded by a later STAR." when it is not held) · "This statement no longer authorises anything." |
  | Revoked (C04) | `Danger` | "**Revoked** · no longer in force" | "Revoked on 2026-12-01 at 11:52 SAST by Refilwe Mokoena." · "Reason: ‹the revocation reason›" · "This statement no longer authorises anything." |
  | Expired (C05) | `Warning` | "**Expired** · no longer in force" | "Its expiry date, 2026-12-19, passed." ("Expired." with no date held) · "This statement no longer authorises anything." |

- **"What this statement says"** (H3) and the statement (`Statement`, 11/15), in the tense of the state: Active "As
  issued on 2026-12-01, Kgosi Kgari Teaching Hospital certifies that Lerato Molefe is entrusted with PAED-010, Leading
  and operating within a clinical team, at level 4, until 2026-12-21, its last day." (", with no expiry"); Superseded or
  Expired "This statement recorded that ‹name› was entrusted with ‹EPA›, ‹title›, at level ‹l› from ‹day› until ‹day›,
  its last day." then "It was superseded and no longer authorises anything." (Superseded) or "It expired and no longer
  authorises anything." (Expired); Revoked "This statement recorded the
  committee’s decision to entrust ‹name› with … ; it was revoked on ‹day› and no longer authorises anything."
- **The fields** (`FieldTable`, 96 pt muted labels; the examples from here on are STAR #5's, the revoked one): Trainee (SemiBold), EPA "PAED-002 · ‹title›", Level (the label, its
  description 9/12 muted under it), EPAs and entrustment scale "College of Paediatricians of South Africa (CPSA) ·
  Paediatric EPA Curriculum (11.1) · CPSA Paediatric Entrustment Scale v11.1" (the curriculum one that lists the EPA,
  in force on the issue day, the trainee's own first; with none in force, the trainee's own, then the lowest id), Issued,
  Expires ("No expiry", the date, or "Would have expired 2026-12-21" when it stopped first), Issued by "Kgosi Kgari
  Teaching Hospital · Paed Annual Review Panel · committee review #2", Ratified "2026-12-01 at 11:50 SAST by Thandi Zulu
  (chair)" (with no ratification, Chair and the issuing chair's name), Rationale, and Evidence: one line each, 9/12, 3 pt
  apart, "Mini-CEX (Paediatrics) #1 · Completed · EPA PAED-001 · rated 4 · encounter 2026-11-19 · last changed 2026-11-29
  05:54 SAST" (the review's start writes the summary, in SAST since flow 20); an MSF activity "Multi-Source Feedback
  (Paediatrics) #22 · Recorded · EPA PAED-010 · no rating recorded · …"; a released campaign its label, then "Released · 8
  responses · closed 2026-11-29 · evidence recorded for PAED-010 and PAED-012, one activity each" (learner feedback says
  its kind first). Past a page the evidence runs on under "Evidence (continued)".
- **The checking line**, only when the STAR is no longer in force, at the body's foot at least 12 pt under the fields,
  9/12 muted: "To check that Wombat produced this certificate, enter its SHA-256 at ‹base URL›/portfolio/verify, without
  an account." An Active certificate's box says to check it instead.
- **The metadata title**: "Lerato Molefe · STAR #2 · PAED-010 at level 4", never the status. Same STAR, same day, same
  bytes.

## The preview

The certificates the replay downloaded and the baseline re-rendered (`design/baseline/pdf/`, git-ignored; 110 dpi, 256
colours, the grey page 256 greys): #1 Active with no expiry, #2 Active with an expiry (as it was downloaded at 4.35) and the same #2 Superseded
now, #5 Revoked in colour and in grey. The replay holds no expired STAR, so Expired is shown by § 0's render of its box
alone (`design/flows/20-pdfs/build-s0/status-expired-300.png`, 300 dpi, test data). The footer and the checking line
show the replay's local base URL. The rationales are the scenario's own words.

## Contrast

The state words on the sheet: `Success` 5.88:1, `Warning` 5.77:1, `Danger` 5.95:1; in grey they fall within 12 luma
levels of each other, so the word, not the colour, tells the states apart (the grey #5 in the preview). Labels `Muted`
5.09:1, the edge `InputBorder` 3.80:1.

## Known gaps

- Expired (C05) and the longest title (C07) were not met in the replay: the box is § 0's render, the page is the boards'.
- The file is the state on the day it was downloaded; a later revocation does not change a copy already held, which is
  why the Active box sends its reader to Verify.
