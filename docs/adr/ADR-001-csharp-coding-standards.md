# ADR-001: C# Coding Standards

## Status: Accepted

## Context

csharp-shared publishes namespace `Shared.Math` (`MathUtils.Add`, `MathUtils.Multiply`), and other repos call it across the repo boundary. Code reviews and generated code need one short set of C# rules that a diff can visibly follow or break. These rules cover the library and any controllers or `Program.cs` entry points added to this repo or its consumers.

## Decision

### Entry points (controllers, `Program.cs`)

1. **Log with `ILogger<T>`, never `Console.WriteLine`.** Controllers and services take `ILogger<T>` through the constructor. `Console.WriteLine` and `Debug.WriteLine` are not used for logging.

   ```csharp
   public class SumController(ILogger<SumController> logger) : ControllerBase
   {
       [HttpPost("sum")]
       public IActionResult Sum(SumRequest request)
       {
           logger.LogInformation("Sum {A} + {B}", request.A, request.B);
           return Ok(MathUtils.Add(request.A, request.B));
       }
   }
   ```

2. **Async all the way, no blocking.** Async methods end in `Async`, return `Task` or `Task<T>`, and are awaited. `.Result`, `.Wait()` and `GetAwaiter().GetResult()` are not allowed. `async void` is only allowed for event handlers.

### Modules (library classes such as `MathUtils`)

3. **Validate inputs with guard clauses.** Public methods check arguments at the top and throw `ArgumentNullException`, `ArgumentOutOfRangeException` or `ArgumentException`. Use the built-in helpers where they exist.

   ```csharp
   public static int Divide(int a, int b)
   {
       ArgumentOutOfRangeException.ThrowIfZero(b);
       return a / b;
   }
   ```

4. **Nullable reference types are enabled.** Every project file sets `<Nullable>enable</Nullable>`. Do not silence warnings with `!` unless a comment explains why the value cannot be null.

5. **Public members have XML doc comments.** Every `public` class and method has a `/// <summary>` comment.

6. **Do not change a public signature in place.** `MathUtils.Add` and `MathUtils.Multiply` are called from other repos. To change parameters or return type, add an overload and mark the old one `[Obsolete]` first.

## Consequences

### Positive

- Deadlocks from blocking on async code are caught in review.
- Consumers of `Shared.Math` do not break silently when the library changes.

### Tradeoffs

- Enabling nullable reference types on an existing project raises warnings that need fixing.
- Overload-then-obsolete takes two releases instead of one.

## Related ADRs

- None in this repo.

## References

- .NET coding conventions (Microsoft Learn)
- Nullable reference types (Microsoft Learn)

Version History:
- v1.0 (2026-12-31): Initial decision
