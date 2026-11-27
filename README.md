# TEACH ME WRONG

> Learn to think. Learn to code. Learn to be right.

An AI-powered programming education platform built around critical thinking.
Instead of memorizing correct answers, learners find mistakes in explanations
and code, fix them, and explain why they are wrong, then prove their skills on
real projects.

**Status:** concept stage. No production code yet.

## Core idea

- **Curated curriculum.** Topics, order, prerequisites and mastery criteria are
  defined by people. AI works inside the curriculum and never changes it.
- **AI Teacher.** Generates learning material for the current topic, adapted to
  what the learner has already completed, following strict prompt rules.
- **Teach Me Wrong challenges.** Statements and code with deliberate mistakes.
  The learner finds the error and explains it.
- **AI Examiner.** A separate AI that evaluates answers against criteria and
  returns structured feedback.
- **Project review.** Practical projects are reviewed by both AIs, backed by
  automated checks, ending in one combined verdict.

Details: [docs/product/vision.md](docs/product/vision.md)

## Repository layout

    .github/   issue and PR templates, CODEOWNERS, workflows
    docs/      product, architecture, decision records
    src/       application code
    tests/     automated tests
    scripts/   development and maintenance scripts

## License

Proprietary. All rights reserved. See [LICENSE](LICENSE).
