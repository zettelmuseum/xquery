# xquery-cli

Experimental native ARM64 command-line wrapper for Saxon Home Edition.

## Current build strategy

The originally suggested Java/GraalVM command cannot produce the requested fully static AArch64 binary: GraalVM Native Image explicitly does not support `--libc=musl` on Linux AArch64. The limitation is documented by GraalVM for current releases.

This repository therefore tests a separate route: SaxonCS-HE 13.1 (the Saxon Home Edition implementation for .NET) with .NET 10 NativeAOT, targeting `linux-musl-arm64`. This is **not** the SaxonJ 12.5 JAR and it is not source-compatible with the Java CLI. SaxonCS-HE implements XQuery 3.1, and the small native command-line front-end in `src/` uses the Saxon API.

The build is intentionally strict: the workflow accepts the output only if it is AArch64 and has no ELF interpreter or `DT_NEEDED` shared-library dependencies. It also executes basic XQuery 3.1 smoke tests before uploading the binary.

## CLI

```sh
xquery-cli -qs:'1 + 2'
xquery-cli -q:query.xq -s:source.xml -o:result.xml
xquery-cli --version
```

Supported options are `-q:FILE` / `-q FILE`, `-qs:EXPRESSION` / `-qs EXPRESSION`, `-s:XMLFILE`, `-o:FILE`, `-t`, `--version`, and `-h`.

## Artifact and Android note

The Actions artifact is named `xquery-cli-linux-musl-arm64`. It is a statically linked **Linux musl AArch64** ELF, not an Android NDK `arm64-v8a` build. Because it has no dynamic libraries, it may be usable from an Android shell, but direct execution on Android is not claimed until tested on a real device. SELinux, executable mount settings, and Android kernel policy can still affect launching it.

To check the ELF locally:

```sh
file xquery-cli
readelf -lW xquery-cli | grep INTERP   # must produce no output
readelf -dW xquery-cli | grep NEEDED   # must produce no output
```

## Build

Pushes to `main` run `.github/workflows/build.yml`. The job builds on a native ARM64 GitHub runner inside an Alpine/.NET 10 container. The resulting binary and SHA-256 file are uploaded as a workflow artifact.

## Status

This is an experimental route. A successful CI build and smoke test prove the binary runs on the ARM64 musl build environment; they do not prove Android-device compatibility. The workflow is the source of truth for the current build status.