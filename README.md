# RelearnCode

## Goal
- Make sure I still rememeber basics and more than basics
- Become a better developer
- Get myself ready to be mid level

Long term: become a solutions / cloud architect (Azure). Learning the fundamentals properly is the foundation for that.

## Rules
1. Claude teaches, questions and reviews, but never writes my lab code.
2. Labs and homework are done by hand: no Copilot, no AI-generated code. Docs and books are allowed.
3. I must be able to explain every line I submit. If I can't explain it, it doesn't count.
4. Being wrong is part of learning. A reasoned wrong answer beats a copied right one.
5. Consistency beats intensity: about 1 hour each weekday, 2–3 hours over the weekend. Never skip two days in a row.

## How each lesson works
1. **Learning goals** are stated up front: the concept (by name) and what I'll be able to do by the end.
2. **One concept at a time.** We don't move on until it's solid.
3. **Start from zero.** Every word gets defined before it's used. If a term appears that hasn't been taught, I stop and ask.
4. The concept in plain words with an everyday picture, then in several contexts (C#, SQL, Vue, APIs, architecture).
5. **Lab**, by hand.
6. **Debrief:** what the lesson was really teaching.
7. **Transfer test:** spot the concept in unfamiliar code, including "leave it alone" cases.
8. **Goals check:** each goal marked ✅ reached, 🟡 partly or ❌ not yet. Anything not ✅ becomes the next warm-up.

## When a concept counts as learned (✅)
Only when I can do all four:
1. Explain it in my own words, without looking anything up
2. Give my own example (not one from the lesson)
3. Spot it in code I haven't seen before
4. Say when it's *not* needed

And honestly answer yes to: "Could I explain this to a junior tomorrow?"

## Extra goals
- **Trade-offs:** for every concept, learn when it's worth applying and when it isn't.
- **CONCEPTS.md:** for every concept, write a definition, a test question, examples from at least two contexts, and warning signs, all in my own words.
- **Read unfamiliar code** for about 20 minutes a week and name the concepts I see.
- **Use the vocabulary** in code reviews and conversations.

## Files in this repo
| File | What it's for |
|---|---|
| `README.md` | The course: goals, rules, method, syllabus |
| `LOG.md` | One entry per session: what I learned, what I struggled with, what's next |
| `CONCEPTS.md` | My concept notebook and the status of every concept |
| `CLAUDE.md` | Notes for Claude (the lecturer), so it can pick up where we left off in a new chat |
| `src/RelearnCode.Labs/` | My hand-written lab code, by module and lab number |

## Syllabus (16 weeks, Dec 2026 – Apr 2027)
- [ ] Week 1: Diagnostic + how code runs (value vs reference types, ref, string immutability) — *in progress*
- [ ] Weeks 2–3: C# in depth (abstraction, interfaces, polymorphism, coupling, dependency injection, generics, collections, LINQ, delegates and lambdas, exceptions) — *started*
- [ ] Week 4: Data structures and complexity (arrays, lists, hash maps, sets, queues, trees, Big-O)
- [ ] Week 5: Async and concurrency (what await does, threads vs tasks, deadlocks)
- [ ] Weeks 6–7: Databases (modelling, normalisation, joins, indexes, execution plans, transactions)
- [ ] Week 8: How the web works (HTTP, REST, status codes, auth, CORS)
- [ ] Weeks 9–10: ASP.NET Core architecture (middleware, dependency injection, EF Core, layering, validation, error handling)
- [ ] Week 11: TypeScript and the JavaScript runtime (event loop, closures, promises, types)
- [ ] Week 12: Vue in depth (reactivity, component design, state management, complex forms)
- [ ] Week 13: Testing and debugging (unit vs integration tests, testable design, systematic debugging)
- [ ] Week 14: Design and code quality (SOLID, patterns, refactoring, code review)
- [ ] Weeks 15–16: Capstone (rebuild the setup wizard alone, with tests, a design doc and a defence)

A week is only ticked when every concept in it is ✅ in `CONCEPTS.md`.

Every lesson ends with an optional "Architect's question". After April: Azure deployment of the capstone.
