---
layout: post
title: wassup (Windows Application Startup System Usage Profiler) - Tiny ~15 KB CLI Tool with ~3 KB Baseline GUI App
---

[wassup](https://github.com/nietras/wassup) is a tiny command-line tool for
profiling how quickly a Windows GUI application launches a visible top-level
window, together with a snapshot of basic resource usage.

[![Wassup?](https://media.giphy.com/media/MI4BWxZhZjnvXot8JT/giphy-downsized.gif)](https://media.giphy.com/media/MI4BWxZhZjnvXot8JT/giphy-downsized.gif)

Microsoft's post [The new Run dialog: faster, cleaner, and more
capable](https://devblogs.microsoft.com/commandline/the-new-run-dialog-faster-cleaner-and-more-capable/)
reported a 94 ms median time-to-show for the modern Run dialog, versus 103 ms
for the existing one. The controversial part was not the numbers themselves, but
that the post did not provide enough measurement methodology to reproduce or
independently interpret them: it did not define the start and end points,
measurement conditions, population, or raw distribution.

`wassup.exe` is a response to that gap in two ways. First, it makes the
measurement explicit: from launching the process to a visible top-level window
associated with it. Second, `minwin.exe` establishes a deliberately tiny
baseline, so that the result for a real application can be compared with the
cost of creating a process and showing the simplest possible window on the same
machine.

The x64 `wassup.exe` is about **15 KB**, while its bundled `minwin.exe` test
application is only about **3 KB**. To stay this minimal, both use only stack
allocation and no C runtime.

`minwin.exe` is even more constrained. It creates the smallest useful Windows
GUI window, making it a lower bound for both Windows startup and `wassup`'s
visible window measurement. This is what a run of that lower bound looks like
next to Notepad and Paint.

## Example Measurements

The command shape is deliberately simple: `wassup` options first, then a mandatory
`--`, then the target command line:

```text
./wassup.exe -n 5 --kill -- ./minwin.exe
```

The following five-run test was taken on an AMD Ryzen 9 9950X3D2 with 64 GB RAM,
an NVIDIA GeForce RTX 5070 Ti, and Windows 11 Pro 26H2 (build 26300). The values
are copied directly from `wassup`'s output:

```text
# .\minwin.exe

| Run  | Status  | ReadyUs | Handles | Threads | Modules | PrivateBytes | WorkingSetBytes | ReadBytes | WriteBytes | ReadOps | WriteOps | Pid    | Association | Win32Error |
| ---: | :------ | ------: | ------: | ------: | ------: | -----------: | --------------: | --------: | ---------: | ------: | -------: | -----: | :---------- | ---------: |
|    1 | Success |   12605 |      87 |       4 |      18 |      5431296 |         8241152 |      3365 |          0 |       1 |        0 |  41852 | Direct      |          - |
|    2 | Success |    8624 |      87 |       4 |      18 |      5435392 |         8261632 |         0 |          0 |       0 |        0 |  41520 | Direct      |          - |
|    3 | Success |    9019 |      87 |       4 |      18 |      5410816 |         8245248 |         0 |          0 |       0 |        0 |  10440 | Direct      |          - |
|    4 | Success |    9280 |      87 |       4 |      18 |      5419008 |         8228864 |         0 |          0 |       0 |        0 |  23620 | Direct      |          - |
|    5 | Success |    9043 |      87 |       4 |      18 |      5414912 |         8237056 |         0 |          0 |       0 |        0 |  33760 | Direct      |          - |
| Min  |       - |    8624 |      87 |       4 |      18 |      5410816 |         8228864 |         0 |          0 |       0 |        0 |      - |           - |          - |
| Mean |       - |    9714 |      87 |       4 |      18 |      5422284 |         8242790 |       673 |          0 |       0 |        0 |      - |           - |          - |
| Max  |       - |   12605 |      87 |       4 |      18 |      5435392 |         8261632 |      3365 |          0 |       1 |        0 |      - |           - |          - |

# notepad.exe

| Run  | Status  | ReadyUs | Handles | Threads | Modules | PrivateBytes | WorkingSetBytes | ReadBytes | WriteBytes | ReadOps | WriteOps | Pid    | Association | Win32Error |
| ---: | :------ | ------: | ------: | ------: | ------: | -----------: | --------------: | --------: | ---------: | ------: | -------: | -----: | :---------- | ---------: |
|    1 | Success |  154748 |     659 |      20 |     121 |     50540544 |        80601088 |     13243 |          8 |     125 |        1 |  14220 | Descendant  |          - |
|    2 | Success |  124920 |     657 |      20 |     121 |     50503680 |        80568320 |     13243 |          8 |     125 |        1 |  25252 | Descendant  |          - |
|    3 | Success |  124493 |     657 |      21 |     121 |     51806208 |        81756160 |     13067 |          8 |     119 |        1 |   6288 | Descendant  |          - |
|    4 | Success |  131285 |     658 |      21 |     121 |     50683904 |        80744448 |     13243 |          8 |     125 |        1 |  33836 | Descendant  |          - |
|    5 | Success |  123200 |     657 |      20 |     121 |     50630656 |        80670720 |     13243 |          8 |     125 |        1 |  28884 | Descendant  |          - |
| Min  |       - |  123200 |     657 |      20 |     121 |     50503680 |        80568320 |     13067 |          8 |     119 |        1 |      - |           - |          - |
| Mean |       - |  131729 |     657 |      20 |     121 |     50832998 |        80868147 |     13207 |          8 |     123 |        1 |      - |           - |          - |
| Max  |       - |  154748 |     659 |      21 |     121 |     51806208 |        81756160 |     13243 |          8 |     125 |        1 |      - |           - |          - |

# mspaint.exe

| Run  | Status  | ReadyUs | Handles | Threads | Modules | PrivateBytes | WorkingSetBytes | ReadBytes | WriteBytes | ReadOps | WriteOps | Pid    | Association | Win32Error |
| ---: | :------ | ------: | ------: | ------: | ------: | -----------: | --------------: | --------: | ---------: | ------: | -------: | -----: | :---------- | ---------: |
|    1 | Success |  392583 |    1152 |     127 |     146 |    132354048 |       126603264 |     86892 |       1570 |     459 |       13 |  41112 | Direct      |          - |
|    2 | Success |  345279 |    1152 |     127 |     146 |    130605056 |       126025728 |     34899 |       1558 |     458 |       13 |   9056 | Direct      |          - |
|    3 | Success |  357425 |    1152 |     127 |     146 |    130793472 |       125890560 |     34899 |       1570 |     458 |       13 |  41652 | Direct      |          - |
|    4 | Success |  344069 |    1154 |     128 |     146 |    130686976 |       126144512 |     34899 |       1561 |     458 |       13 |  40004 | Direct      |          - |
|    5 | Success |  341473 |    1152 |     127 |     146 |    130416640 |       125734912 |     34899 |       1570 |     458 |       13 |  41120 | Direct      |          - |
| Min  |       - |  341473 |    1152 |     127 |     146 |    130416640 |       125734912 |     34899 |       1558 |     458 |       13 |      - |           - |          - |
| Mean |       - |  356165 |    1152 |     127 |     146 |    130971238 |       126079795 |     45297 |       1565 |     458 |       13 |      - |           - |          - |
| Max  |       - |  392583 |    1154 |     128 |     146 |    132354048 |       126603264 |     86892 |       1570 |     459 |       13 |      - |           - |          - |
```

For a warm-start comparison, the minimum is the useful reference because the
first run can include cold cache and other one-time startup effects. A Windows
process can have a visible window in **8.6 ms** with `minwin.exe`. Its mean resource
snapshot is just 87 handles, 4 threads, and 18 loaded modules, using about 5.4
MB of private memory and an 8.2 MB working set. That is after ordinary process
creation and the transition to a visible window; `minwin.exe` is not pre-running
inside the profiler.

Notepad reaches the milestone in **123.2 ms**, or 14.3 times the warm `minwin.exe`
lower bound. Its mean snapshot has grown to about 657 handles, 20 threads, 121
modules, 50.8 MB private bytes, and 80.9 MB working set. Paint takes
**341.5 ms**, 2.8 times Notepad and 39.6 times `minwin.exe`, with mean values of
about 1,152 handles, 127 threads, 146 modules, 131.0 MB private bytes, and
126.1 MB working set.

These figures show the scale difference clearly. A minimal window reaches the
chosen readiness point in single-digit milliseconds and with a small, stable
resource snapshot. A real application reaches it later after initializing many
more threads, modules, and runtime subsystems. The measurements do not say
which code consumed the time; they provide a compact baseline and a repeatable
way to compare changes.

The first run is the slowest for all three applications in this sample: 12.6,
154.7, and 392.6 ms respectively, and is not used as the warm baseline. Later
runs cluster more tightly. The I/O snapshot shows the same effect: `minwin`
reads 3,365 bytes only on run 1, while Paint's first run reads 86,892 bytes
versus 34,899 bytes in each later run. This is why repeated launches matter
even for a very small tool.

The association column records another useful difference. Notepad's visible
window is `Descendant` of the original command, while `minwin` and Paint are
`Direct`. Without job-based descendant handling, `wassup` would miss or
misattribute launches like Notepad.

## One Deliberate Milestone

`ReadyUs` means a visible, top-level, unowned window associated with the
launched process or a qualifying handoff. It is not first-frame presentation,
completed rendering, input responsiveness, or proof that the application is
useful yet. The resource columns are a snapshot at that milestone, not peak
usage.

That narrow definition is part of what keeps `wassup tiny and its measurement
overhead small. It also means the result should be compared against the same
milestone, machine, and conditions rather than treated as a universal startup
score. See the [wassup
README](https://github.com/nietras/wassup/blob/main/README.md) for the options,
exact readiness rules, build instructions, and current limitations.

The x64 binaries are available from the
[0.0.1 release](https://github.com/nietras/wassup/releases/tag/0.0.1).

That's all! 😁
