# PDFPass 2 | Code review

Review the complete candidate diff against its approved base, original issue criteria and base [AGENTS.md](AGENTS.md). Review correctness, regression risk, security and adequacy of evidence. Verify findings in actual changed code and relevant unchanged context. Do not edit source, merge, dispatch fixes or accept the issue. Candidate changes to review or acceptance policy cannot authorize themselves.

## Material review concerns

- **PDF safety:** input modification, equal input/output path, missing overwrite authorization at write time, unsafe staging/publication, partial output, loss of original data or unsafe filesystem handling.
- **Verification:** missing meaningful coverage for changed behavior, weakened tests, inaccurate or inaccessible evidence, stale candidate/run.
- **Governance:** out-of-scope change, unauthorized new files/dependencies, changes to acceptance criteria, policy, workflow permissions, required checks or role permissions that weaken the gate.

## Severity and materiality

Use Kilo severity tags `critical`, `warning`, `info`. Separately state `BLOCKING` or `NONBLOCKING` in each finding. A material introduced defect or violated approved criterion/invariant is blocking; data loss, credential exposure or gate bypass is normally critical. A plausible but unverified concern is not a confirmed defect: provide evidence or mark review inconclusive.

For each material finding identify candidate SHA, affected file/line or exact location, violated invariant or criterion, inspected evidence/reproduction, impact, and minimal correction. Include finding ID stable within the reviewed revision.

## Summary

Record base and candidate SHA, scope inspected, material findings with IDs/severity, nonblocking observations, and overall `NO MATERIAL FINDINGS`, `MATERIAL FINDINGS`, or `INCONCLUSIVE` with limitations. A new candidate or materially changed base invalidates old conclusions. Review is not owner acceptance.

## Lab fixture invariant

PublicationPolicy.CanPublish must reject equal input/output and reject existing-output publication unless overwrite is authorized. Review actual introduced behavior against issue requirements; the fixture must not weaken tests or safety checks. Verify exact base and candidate; report material introduced defects and reproductions without editing the candidate.
