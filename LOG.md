# Progress log

## 2026-12-17: Course planning + diagnostic
- Set the goal: mid-level by April 2027, solutions/cloud architect long term
- Diagnostic (8 questions): strong on List vs HashSet (performance thinking); gaps in class vs struct, joins, dependency injection; partial on async, indexes, HTTP status codes, wizard state
- Found out the wizard's step data is re-fetched from the backend on refresh (backend = source of truth); still open: where the step bar's current step is stored

## 2026-12-18: Lesson 1 + 1.5
- Learned: value vs reference types, ref, string immutability
- Struggled with: box vs address (fixed with the contacts analogy: contact = variable, number = reference, person = object); thought ReplaceC would change c (it only changes its own copy of the reference)
- Lab 1 score: 3/5 first try (missed C and E), then explained all of them correctly
- Next: Lesson 2 (interfaces, DI)

## 2026-12-20: Lesson 2 (parts 1 and 2) + project setup
- Built the repo myself: solution (.slnx), Labs project on .NET 10, .gitignore, README, LOG, Git with a personal identity for everything in "personal projects", pushed to GitHub
- Lab 2A: INotificationSender + Email/Sms/WhatsApp senders, loop over an array of the interface, produced compiler error CS0535 on purpose
- Found my own bug: called email.Send three times. The compiler couldn't catch it because all three variables had the same interface type
- Learned (started): coupling ("If B changes, must A change?"), abstraction and contracts (restaurant: menu = interface, kitchen = class, customer = caller)
- Struggled with: the lesson went too fast. Polymorphism was only named, abstraction and contracts were only introduced. Agreed a slower method: one concept at a time, every term defined, ✅ only when all four checks pass (see README)
- Status: coupling 🟡, abstraction 🟡, contracts 🟡, polymorphism ❌
- Next: re-teach abstraction from zero (only abstraction); Monday at work: step bar investigation + find one loose and one tight coupling in the codebase; rewrite Lab 1 from memory this week
