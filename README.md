# xquery-cli

Experimental native ARM64 command-line wrapper for Saxon Home Edition.

## Current build strategy

The originally suggested Java/GraalVM command cannot produce the requested fully static AArch64 binary: GraalVM Native Image explicitly does not support `--libc=musl` on Linux AArch64. The limitation is documented by GraalVM for current releases.

This repository uses a separate route: SaxonCS-HE 13.1 (the Saxon Home Edition implementation for .NET) with .NET 10 NativeAOT, targeting `linux-musl-arm64`. This is **not** the SaxonJ 12.5 JAR and it is not source-compatible with the Java CLI. SaxonCS-HE implements XQuery 3.1, and the small native command-line front-end in `src/` uses the Saxon API.

**Important source/licensing distinction:** SaxonCS is a separate .NET product port; its C# source is not published as the open-source SaxonJ source is. This build therefore does not meet a requirement that every part of the engine be built from the publicly available SaxonJ sources. It is an alternative implementation of the HE edition, chosen here because NativeAOT can create a static ARM64 musl executable.

The build is intentionally strict: the workflow accepts the output only if it is AArch64 and has no ELF interpreter or `DT_NEEDED` shared-library dependencies. It also executes basic XQuery 3.1 smoke tests before uploading the binary.

## CLI

```sh
xquery-cli -qs:'1 + 2'
xquery-cli -q:query.xq -s:source.xml -o:result.xml
xquery-cli --version
```

Supported options are `-q:FILE` / `-q FILE`, `-qs:EXPRESSION` / `-qs EXPRESSION`, `-s:XMLFILE`, `-o:FILE`, `-t`, `--version`, and `-h`.

## Artifact and Android note

The Actions artifact is named `xquery-cli-linux-musl-arm64`. It is a statically linked **Linux musl AArch64** ELF, not an Android NDK `arm64-v8a` build. It has no ELF interpreter or `DT_NEEDED` dependencies. Its LOAD segments use 64 KiB alignment. Because it has no dynamic libraries, it may be usable from an Android shell, but direct execution on Android is not claimed until tested on a real device. SELinux, executable mount settings, and Android kernel policy can still affect launching it.

To check the ELF locally:

```sh
file xquery-cli
readelf -lW xquery-cli | grep INTERP   # must produce no output
readelf -dW xquery-cli | grep NEEDED   # must produce no output
```

## Build

Pushes to `main` run `.github/workflows/build.yml`. The job builds on a native ARM64 GitHub runner inside an Alpine/.NET 10 container. The resulting binary and SHA-256 file are uploaded as a workflow artifact.

## Status

The 21 December 2026 CI build passed on a native ARM64 musl runner. The ELF checks passed and all smoke tests passed: scalar evaluation, XQuery 3.1 map/array lookup, and query-file execution with an XML context item. This proves execution on the ARM64 musl build environment; it does not prove Android-device compatibility. The current workflow remains the source of truth for subsequent builds.