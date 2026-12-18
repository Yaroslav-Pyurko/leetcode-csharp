# AGENTS.md

Guidance for Claude when working in this repository.

**Maintain this file as you go.** The owner has given standing permission to
edit it without asking: correct anything you find stale, record decisions and
conventions as they are agreed, and keep the backlog below current. He reviews
the diff before committing, so a wrong edit costs nothing but is still worth
avoiding. Do not let this file drift - a stale CLAUDE.md is worse than none.

## What this is

LeetCode solutions in C#, targeting .NET 11 (moved from .NET 10 on 2026-11-17;
the TFM is set only in `Directory.Build.props`). Three projects, wired together
by `LeetCode.slnx`:

| Path | What |
|---|---|
| `src/LeetCode` | the solutions (class library) |
| `tests/LeetCode.Tests` | xUnit tests, one file per solution |
| `benchmarks/LeetCode.Benchmarks` | BenchmarkDotNet console app |

Two READMEs, cross-linked: the root one carries the problem index with per-
problem complexity, `benchmarks/LeetCode.Benchmarks/README.md` carries how to run
the benchmarks and what past runs measured. Prose that cannot live in a name
belongs in one of those two - see the comments section below.

## Commands

```bash
dotnet build
dotnet test
dotnet run -c Release --project benchmarks/LeetCode.Benchmarks -- --filter *
```

`-c Release` on the benchmarks is mandatory. On a Debug build BenchmarkDotNet's
`OptimizationsValidator` aborts the run before measuring anything, and the error
names the referenced `LeetCode` assembly rather than the configuration, which
reads as a different problem than it is. See the benchmarks README.

## Building and testing from the cloud container

The repository lives on the user's Windows machine and is reached through the
device bridge. The container starts with **no .NET SDK**, and nuget.org is
blocked by its network policy, but a build is still possible:

- `apt-get install dotnet-sdk-10.0` works (Ubuntu's own package; Microsoft's
  download sites are blocked). That covers .NET 10 only. Canonical ships STS
  releases (9, 11) to LTS Ubuntu **only through `ppa:dotnet/backports`**, never
  the main archive, so `dotnet-sdk-11.0` will not appear in noble by waiting.
  Rechecked 2026-11-20: `ppa.launchpadcontent.net` now answers (its
  `dists/noble/Release` returns 200), so that domain is no longer the blocker.
  The signing key is: `add-apt-repository` needs `api.launchpad.net`, and
  `keyserver.ubuntu.com` and `launchpad.net` are refused too, so the PPA cannot
  be added with a verified key. Do **not** work around this with
  `[trusted=yes]` - that installs unverified system packages over a proxy this
  session does not control. Allowing `keyserver.ubuntu.com` is the single
  change that would unlock `dotnet-sdk-11.0` here. Until then the container
  cannot build the `net11.0` projects: ask him to build and test locally.

  There is also no shell on the owner's machine. The remote-devices bridge
  exposes listing, staging and committing files plus computer use
  (screenshot/click/type) - there is no `device_bash`, so commands cannot be run
  there directly. The one workable route is computer use: open a terminal, type
  `dotnet test > ci.txt 2>&1`, then read `ci.txt` back through the bridge rather
  than squinting at screenshots. It needs the owner's per-session approval, so
  reserve it for jobs with several build-fix-rebuild rounds.
- Packages come from the owner's cache, `C:\Users\Yaroslav\.nuget\packages`.
  `tests/LeetCode.Tests/obj/project.assets.json` lists exactly which `.nupkg`
  files the test project needs (18 as of 2026-10-15). Stage them into one
  folder and point a `nuget.config` with `<clear/>` at it.
- Stage the sources into a scratch copy of the repo and run `dotnet test` there.
  Never write `nuget.config` or build output back to the device.

The SDK and the staged copy live only as long as the session. Benchmarks need
BenchmarkDotNet and a long tail of dependencies and have not been set up this
way; for a quick comparison a throwaway Stopwatch console in the scratchpad is
enough, and real numbers still come from the owner's machine.

State that code compiles or that tests pass only if you ran them in this
session; otherwise verify by reasoning or a Python re-implementation, and ask
the user to run `dotnet test`.

Files written back to the device must keep the repo's encoding: **UTF-8 with BOM
and CRLF** for `.cs` and `.csproj`, CRLF without BOM for `.md` and `.slnx`.

The owner switches git branches between turns, so the working tree can change
under you with no message in the conversation. A file you wrote earlier may come
back looking reverted - that is a checkout, not someone rejecting the edit, and
re-applying it blindly would write one branch's content onto another. Before
editing any file you have not read *this turn*, re-read it from the device and
diff against your copy. `.git/HEAD` names the current branch if it matters which
one you are about to change.

## Naming and layout

| Kind | Path | Type and namespace |
|---|---|---|
| Solution | `src/LeetCode/LC####_Problem.cs` | `LC####_Problem` in `LeetCode` |
| Test | `tests/LeetCode.Tests/LC####_ProblemTests.cs` | `LC####_ProblemTests` in `LeetCode.Tests` |
| Benchmark | `benchmarks/LeetCode.Benchmarks/LC####_ProblemBenchmark.cs` | `LeetCode.Benchmarks` |
| Shared helper | `src/LeetCode/Common/` | `LeetCode.Common` |

`ListNode` and `TreeNode` are LeetCode's own definitions and keep LeetCode's
lowercase field names (`val`, `next`, `left`, `right`). Do not "fix" those.

`LC0642_DesignSearchAutocompleteSystem` currently has no namespace at all. That
is a known defect, not a pattern to copy.

Style is defined by the root `.editorconfig`: file-scoped namespaces (existing
files are still block-scoped, see the backlog), Allman braces, four spaces,
`_camelCase` private fields, `s_camelCase` private static fields, `var` everywhere
(the owner's preference). `Baselines/` is marked `generated_code` there, so style
rules never flag the verbatim copies. Test methods read
`Method_Scenario_ExpectedResult`; several older files predate that and are on the
backlog.

One test class per solution, and inside it prefer **a single `[Theory]` with
`InlineData` rows** over several methods. Do not split a group of cases into its
own method just to give the group a name - if the signature is the same, it is
the same test, and the rows say what the name would have. A second method earns
its place only when it genuinely needs a different signature or fixture. An
assertion that holds for every row (for example "the input array is not
modified") belongs inside the one theory, where it is checked on every row rather
than on one hand-picked case.

## Write to the LeetCode constraints, and no further

Every solution targets one problem with a published Constraints section. Code
that handles inputs the constraints rule out is dead weight: it can never run, it
still has to be read and maintained, and it hides which guarantees the algorithm
actually relies on. Read the constraints before adding a guard, and delete guards
that the constraints make unreachable.

LC0014 is the worked example. Its constraints are `1 <= strs.length <= 200`,
`0 <= strs[i].length <= 200`, lowercase letters only when non-empty. So:

- `if (strs.Length == 0)` was removed - the array is never empty, `strs[0]` is
  always safe.
- Test rows with whitespace characters were removed - out of the alphabet.
- Test rows with empty strings stayed - `0 <= strs[i].length` allows them.

The same applies to test data: a row exercising input the constraints forbid
proves nothing about the submitted solution.

This is a rule about *unreachable* code, not about correctness: keep any check the
constraints permit to matter.

The rule was applied to LC0014 all the way down. An earlier version of its theory
also asserted that the input array came back unreordered - a regression pin for a
real defect, the old `Array.Sort(strs)`. The owner removed it too, on the grounds
that LeetCode does not require it and that nothing in this repository calls the
method except the test itself. So the precedent is strict: beyond-spec checks go,
even ones guarding a defect that actually happened. A rewrite reintroducing a
sort would be a deliberate act, not a silent regression.

## Comments: the owner does not want them

His position, and it should be treated as the default: name things so that a
comment is never needed, because comments cost maintenance and rot silently.
In practice:

- Never write a comment that restates the line below it.
- A magic number becomes a named constant derived from its source of truth.
  `int.MaxValue / 10` beats `214_748_364` plus a comment explaining where
  `214_748_364` came from - the compiler folds it and it cannot drift.
- An explanation attached to a variable belongs *in the variable's name*.
- A block that needs a heading comment usually wants to be an extracted method
  with that heading as its name.

Facts that genuinely cannot live in a name - asymptotic complexity, external
constraints, why an obvious alternative was rejected - go in a README, or get
encoded as a test whose name carries the fact (`Fib_46_ReturnsLargestValueThatFitsInInt`
documents an overflow boundary and fails if it stops being true; a comment
cannot do that).

Where the prose goes. The root README carries the index table - a one-cell
approach label and the complexity per solution; the benchmarks README carries
measurements and anything about *how fast*. A longer-form Notes section was once
added to the root README for LC0509 and then removed again, so the repository
currently keeps no per-problem prose beyond the table row; do not reintroduce one
without asking. The default stands: if a fact cannot live in a name, prefer a
test name that pins it, and otherwise leave it out.

If you do write an XML doc comment, remember it is XML: a bare `<` starts a tag
and makes the comment malformed (CS1570, currently invisible because
`GenerateDocumentationFile` is off). Prefer phrasing that avoids the character -
"the range [0, 30]" rather than "0 &lt;= n &lt;= 30".

## Benchmarks

- `Baselines/` holds implementations kept only for comparison, copied
  **verbatim** from wherever they came from. Never tidy them up - that changes
  what is being measured. They are not submissions and must not move to `src/`.
- Generated input uses a fixed seed. Never an unseeded `Random`.
- Construct the objects under test once, in fields, so the measurement is the
  method and not the allocation.
- At nanosecond scale, compare marginal cost across two input sizes rather than
  totals; the fixed per-call overhead cancels.
- Results and their interpretation live in
  `benchmarks/LeetCode.Benchmarks/README.md`, not in code comments.

## Agreed backlog

Reviewed and accepted, not yet done. Roughly in order of leverage. Every item
was re-checked against the working tree on 2026-11-30.

1. Turn on `EnforceCodeStyleInBuild`. This is the last step of the style arc and
   the reason the namespace conversion was done at all: until it is on, the
   `.editorconfig` severities show only in the IDE and the build ignores them.
   With `TreatWarningsAsErrors` already on, every style `warning` then fails the
   build - which is the point, but it means the switch must be flipped only once
   the IDE shows none. Still absent from `Directory.Build.props` as of
   2026-11-30.

   Cleared as of 2026-11-20: IDE0161 (0 left, all 47 files converted), IDE0011
   braces (0 left), IDE0055 trailing whitespace (0 left), IDE1006 and IDE0044
   (gone with the LC0642 rewrite).

   What has **not** been counted, because it needs a compiler and not a regex:
   IDE0005 unused usings, the rest of IDE0055 formatting, and IDE2000-2003 blank
   lines. Flip the flag locally first and read the list before committing it.
2. `LC0200_NumberOfIslandsBenchmark` was run once, on 2026-08-26 (BenchmarkDotNet
   0.15.8, .NET 10.0.10), but the report stayed in the gitignored
   `BenchmarkDotNet.Artifacts/` and its section in the benchmarks README still
   says "Not run yet". That run predates the 2026-12-17 swap, so in it
   "Recursive DFS (src)" is today's `Baselines/LC0200_RecursiveDfs` and the
   iterative row is the old `Baselines/LC0200_IterativeDfs`, which `src` now
   matches. What it recorded:

   | Method | LandDensity | Mean | Ratio | Allocated |
   |---|---:|---:|---:|---:|
   | Grid clone only (overhead) | 0.3 | 19.72 us | 0.07 | 84.4 KB |
   | Iterative DFS (explicit stack) | 0.3 | 201.95 us | 0.68 | 84.59 KB |
   | Recursive DFS (src) | 0.3 | 294.84 us | 1.00 | 84.42 KB |
   | Grid clone only (overhead) | 0.55 | 19.68 us | 0.05 | 84.4 KB |
   | Iterative DFS (explicit stack) | 0.55 | 323.75 us | 0.78 | 88.59 KB |
   | Recursive DFS (src) | 0.55 | 412.61 us | 1.00 | 84.42 KB |

   The repository has since moved to `net11.0`, so re-run before copying the
   numbers in, and update the "net10.0" line at the top of the Results section
   at the same time.
3. Comments that contradict the comments section above are still in `src`:
   `LC0088` (three block-heading comments), `LC0198` (five), `LC0509` (two
   variable comments), `LC0859` (one), and `LC0642` (an XML summary naming the SKB Kontur origin). The XML docs in
   `Common/` (`LinkedListBuilder`, and the "by LeetCode" summaries on `ListNode`
   and `TreeNode`) are lower priority; decide whether helpers are exempt.
4. Broken links in `benchmarks/LeetCode.Benchmarks/README.md`: the LC0509 results
   point to `../../README.md#509---fibonacci-number`, an anchor that went away
   when the root README notes were removed; and the "509 - Fibonacci Number" note
   links `src/LeetCode/LC0198_HouseRobber.cs` and
   `benchmarks/LeetCode.Benchmarks/README.md#...` as if from the repository root,
   so both resolve wrongly from the benchmarks folder. That note was evidently
   moved over from the root README unchanged, and it is per-problem prose of the
   kind the comments section says the repository no longer keeps: decide whether
   it stays (and fix its links) or goes.

## Done

- `LC0200` rewritten (2026-12-17) from recursive DFS to an explicit
  `Stack<(int Row, int Col)>`, so an all-land 300 x 300 grid no longer nests
  90,000 calls. It also walks the grid row-major, marks cells on push so none
  enters the stack twice, uses a `static` helper and `Land` / `Water`
  constants, and lost both its comments. It still sinks the input grid in
  place: LeetCode does not forbid that, and per the LC0014 precedent no test
  pins the input. New tests: a diagonal-only row (5 islands, pins the 4-way
  neighbourhood) and `NumIslands_LargestAllLandGrid_ReturnsOne`, which would
  have crashed the test host on the old code. The old solution is kept
  verbatim as `Baselines/LC0200_RecursiveDfs` and the benchmark now compares
  `src` against it. `Baselines/LC0200_IterativeDfs` is no longer referenced
  and should be deleted.
- Test gaps closed (2026-12-07): `LC0088` gained six rows, two for each
  untested branch - the `nums1[m - 1] <= nums2[0]` fast path (strict and with
  a tie), the `nums2[n - 1] <= nums1[0]` fast path (`m < n`, `m > n` with an
  overlapping `Array.Copy` inside `nums1`, and a tie), and the general merge
  ending in the `j >= 0` tail copy. `LC0007` gained `int.MinValue -> 0`, the
  input its guard exists for. Expected values were checked against a Python
  re-implementation of both solutions, not by running `dotnet test`.
- Every file converted to file-scoped namespaces: 47 of them in one pass (20 in
  `src`, 20 in `tests`, 6 in `benchmarks`; `Program.cs` has top-level statements
  and no namespace). Done by script with a brace-balance check per file rather
  than by hand.
- Guards the constraints make unreachable deleted from `LC0198` (both),
  `LC0020`, `LC0026` and `LC0200`, plus the redundant 0-9 shortcut in `LC0009`.
  `LC0007`'s `int.MinValue` guard was deliberately left - its constraint allows
  that input.
- `LC0642` rewritten: namespace added, `currentQuery += c` replaced by a
  `StringBuilder` (was O(n^2)), fields renamed to `_root` / `_currentNode` /
  `_currentQuery` with `_root` made `readonly`, `ContainsKey` + indexer folded
  into `TryGetValue`, and `'#'` / `3` lifted into `EndOfSentence` and
  `SuggestionCount` - which let the comment explaining `'#'` go away with the
  literal.
- Braces added to the 8 remaining single-statement bodies (`LC0007`, `LC0242`,
  `LC0859`, `TreeBuilder`) and trailing whitespace stripped from 8 lines across
  four test files.
- `LC0007`'s magic numbers replaced by `MaxBeforeAppendingDigit` and
  `LastDigitOfMaxValue`, both derived from `int.MaxValue`. This is the example
  the comments section of this file cites, and the file itself had been
  violating it; the comment spelling out the arithmetic went away with the
  literals.
- Test project migrated from the deprecated `xunit` 2.9.3 to
  **`xunit.v3.mtp-off` 4.0.1**. Read that package name before changing it: the
  plain `xunit.v3` package enables Microsoft Testing Platform and marks the
  project as an MTP application, which the .NET 10 SDK refuses to run through
  `dotnet test`:

      error: Testing with VSTest target is no longer supported by
      Microsoft.Testing.Platform on .NET 10 SDK and later.

  Visual Studio's Test Explorer kept working throughout (it goes through
  `xunit.runner.visualstudio`), so the breakage was invisible until someone ran
  `dotnet test` from a shell - and CI runs exactly that. `xunit.v3.mtp-off` is
  the officially published MTP-free variant at the same version, and it keeps
  `dotnet test`, the CI workflow and `coverlet.collector` working untouched.

  Moving to MTP properly is a later, larger decision: it needs
  `"test": { "runner": "Microsoft.Testing.Platform" }` in a `global.json`, and
  `coverlet.collector` is a VSTest data collector that would have to be replaced
  by `Microsoft.Testing.Extensions.CodeCoverage`.

  `Microsoft.NET.Test.Sdk`, `xunit.runner.visualstudio` 3.1.4 and
  `coverlet.collector` all carried over unchanged, and `OutputType=Exe` never
  had to be added by hand. Two predictions written here beforehand were wrong:
  that `OutputType` would need adding, and that the stricter v3 analysers plus
  `TreatWarningsAsErrors` would fail the build over the untyped
  `IEnumerable<object[]>` MemberData sources. Neither happened.

  **Expected test count is 130** (121 as of 2026-11-05, plus seven rows on
  2026-12-07 and two LC0200 tests on 2026-12-17; not yet confirmed by a run). Tests whose input is a
  jagged array (`int[][]`, `char[][]`) pass it as strings - JSON in `LC0056`,
  one string per row in `LC0200` - because xUnit v3 cannot serialise jagged
  arrays, and a `MemberData` source built from them collapses into a single
  entry in Test Explorer (all rows still run). If the number ever drops without
  a test being deleted, suspect discovery, not the tests.
- `Directory.Build.props` at the root carries `TargetFramework`,
  `ImplicitUsings`, `Nullable`, `IsPackable` and `TreatWarningsAsErrors` for all
  three projects; the csproj files keep only what is genuinely theirs, and
  `src/LeetCode/LeetCode.csproj` is now empty apart from a pointer comment.
  Zero warnings is an enforced invariant rather than a snapshot.
- Root `.editorconfig` with the full code style, merged from the former
  `my_defaul_style.editorconfig` and modernised (file-scoped namespaces, C# 12-13
  options, `_camelCase` / `s_camelCase` fields). Charset follows the repo:
  UTF-8 with BOM for `.cs` and `.csproj`, without BOM for everything else.
  13 IDE rules are raised to `warning`, but they are IDE-only until
  `EnforceCodeStyleInBuild` lands - see item 1.
- CI on GitHub Actions: `.github/workflows/ci.yml` restores, builds and tests
  on every push and pull request to `main`. Benchmarks are deliberately not run
  there - shared runners produce meaningless nanosecond numbers.
- Benchmarks split out of the test project into
  `benchmarks/LeetCode.Benchmarks` (they had been silently breaking the build).
- Root `README.md` with the problem index, complexity per solution, build
  commands, and cross-links to the benchmarks README.
- `LC0026` rewritten to two pointers, `LC0217` to a `HashSet`, `LC0509` to a
  rolling pair - all three were asymptotically worse than the problem intended.
- `LC0509` benchmarked against two community variants; results and analysis are
  in the benchmarks README.
- Nullable signatures corrected across `LC0021`, `LC0094`, `LC0144`, `LC2236`
  and `LC0642`, taking the build from 21 warnings to zero. Each change follows
  the problem's constraints rather than silencing the analyser: LC0094 and
  LC0144 accept `[0, 100]` nodes and LC0021 accepts `[0, 50]`, so `null` is a
  legal argument and the parameters say so; LC2236 has exactly three nodes, so
  its children use `!`. Fixing the two public tree signatures alone cleared 12
  of the 21. The same pass dropped the needless `ref List<int>` and renamed
  `inOrder` / `preOrder` to PascalCase.
- `LC0056` replaced sort-then-sweep with counting by start coordinate, which
  the bound `0 <= start <= end <= 10^4` allows: O(n + 10^4) instead of
  O(n log n). It always pays the fixed 10^4 scan, so on small inputs the sort
  was faster; a rough Stopwatch run put it at about 5x faster at n = 10^4,
  break-even near n = 1000. It was then replaced again by a sweep line over
  per-point open/close counts sized to the largest end, which writes the result
  into the input array instead of allocating; at most as slow as the counting
  version, and much faster when coordinates are small.
- `LC0042` added: two pointers advancing from the side with the smaller running
  maximum, O(n) time and O(1) space. `Trap_TallestWallsAroundLongestValley_FitsInInt`
  pins that the largest answer the constraints allow, (2*10^4 - 2) * 10^5, fits
  in `int`.
- `LC0014` rewritten from sort-then-compare to a vertical scan: it no longer
  reorders the caller's array, no longer discards whitespace-only elements, and
  drops from O(m * n log n) to O(n * m). The solution and its test rows were then
  trimmed to exactly what the LeetCode constraints allow.
