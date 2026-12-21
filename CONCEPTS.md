# Concept notebook

Every concept gets an entry, written **in my own words**.
A concept is ✅ only when I can: explain it without looking, give my own example, spot it in unfamiliar code, and say when it's not needed.

## Status

| Concept | Status | Taught in | Notes |
|---|---|---|---|
| Value types vs reference types | 🟡 | Lesson 1 | Explained well; still need my own example and "when it matters" |
| `ref` | 🟡 | Lesson 1 | Understood; still need my own example |
| Immutability (strings) | 🟡 | Lesson 1.5 | Understood; still need my own example and where else it shows up |
| Source of truth | 🟡 | Diagnostic Q5 | Seen in the wizard; not formally taught yet |
| Coupling | 🟡 | Lesson 2 | Applied the test well; need my own example and when it's acceptable |
| Abstraction | ✅ | Lesson 3 (2026-12-21) | All five goals met; write my own entry below |
| Contracts | 🟡 | Lesson 2 | Introduced only; next lesson (builds on abstraction) |
| Polymorphism | ❌ | — | Only named so far; needs its own lesson |
| Dependency injection | ❌ | — | Lesson 2 part 3 (after abstraction and polymorphism) |

Coming later: cohesion, separation of concerns, side effects, complexity (Big-O), trade-offs.

## Template (copy for each concept)

```markdown
## <Concept name>
- **Definition (my words):**
- **Test question:**
- **Everyday picture:**
- **Example in C#:**
- **Example in another context (Vue, SQL, API...):**
- **Warning signs in code:**
- **When it's NOT needed / trade-offs:**
```

## My entries

<!-- Write each concept here, in your own words, after its lesson. -->

## Abstraction
- **Definition (my words):** Abstraction is the concept of hiding the complicated logic of code inside while exposing the easier to read and understand dtuff outside like the name of a function, its parameters and what it returns.
- **Test question:** Can I use this without knowing how it works inside, and is the outside simpler than the inside?
- **Everyday picture:** Sending an EFT in your banking app. You only get to see the forms to add receiver details, the amount you want to send, the reference, and whether to make it instant. You dont get to see how the bank verifies the receivers details, connects with the receivers bank, and actually sends the money to the receiver. 
- **Example in C#:** A function like Send in LAB 2 , WHERE HOW AN EMAIL, SMS, OR WhatsApp is being sent is hidden from you, and all you have to do is to call the function Send and it does the work for you.
- **Example in another context (Vue, SQL, API...):** In SQL how a select goes through the DB, finds a match and returns the data to you is abstracted. All you know is calling a Select and adding the clauses then you get the data you were looking for.
- **Warning signs in code:** When there's a specific kind of logic that can chnage being repeated in multiple places in your code base, and if that logic ever changes then you have to make the change in a lot of places or if a function named in specific way like saveData but it saves data to db then sends an email inside.
- **When it's NOT needed / trade-offs:** Its not needed if the code you want to abstract is already easy and straight to the point like adding 1 to a number, or the thing you are trying to abstract is already abstracted, like trying to create a function that only calls console.log() inside. console.log() is already abstracted and a new function that only does this is useless.

