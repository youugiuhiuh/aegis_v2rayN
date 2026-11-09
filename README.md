# aegis_v2rayN

### A customized GUI client for Windows, Linux, and macOS with native [XDRIVE](https://github.com/XTLS/Xray-core) object storage relay support. Based on [v2rayN](https://github.com/2dust/v2rayN).

[![Release](https://img.shields.io/github/v/release/youugiuhiuh/aegis_v2rayN?logo=github&label=Release)](https://github.com/youugiuhiuh/aegis_v2rayN/releases)
[![Windows](https://img.shields.io/badge/Windows-supported-0078D6?logo=windows)](https://github.com/youugiuhiuh/aegis_v2rayN)
[![Linux](https://img.shields.io/badge/Linux-supported-FCC624?logo=linux&logoColor=000)](https://github.com/youugiuhiuh/aegis_v2rayN)
[![macOS](https://img.shields.io/badge/macOS-supported-000000?logo=apple)](https://github.com/youugiuhiuh/aegis_v2rayN)
[![GPG Signed](https://img.shields.io/badge/GPG-signed-4B32C3?logo=gnuprivacyguard)](https://github.com/youugiuhiuh/aegis_v2rayN)

---

## Highlights / 特性亮点

- **Native XDRIVE Object Storage Relay / 原生 XDRIVE 存储中继**：
  - Native GUI configuration for Xray-core's `xdrive` transport (Google Drive, Cloudflare R2, AWS S3, Yandex Cloud S3, ArvanCloud S3, Custom S3).
  - Full clipboard share link import & export compatibility with Aegis server.
  - Automatic Mux enforcement and Google Drive performance parameter tuning.
- **Cross-Platform / 跨平台支持**：Windows (WPF & Avalonia UI), Linux, macOS.

---

## Download / 下载

Download the latest release here:

在这里下载最新版本：

[https://github.com/youugiuhiuh/aegis_v2rayN/releases](https://github.com/youugiuhiuh/aegis_v2rayN/releases)

---

## Supported Platforms / 支持平台

| Platform / 平台 | x64 | x86 | arm64 | riscv64 | loong64 | ppc64le |
| --- | --- | --- | --- | --- | --- | --- |
| Windows | ✅ | ✅ | ✅ | - | - | - |
| Linux | ✅ | ✅ | ✅ | ✅ | ✅ | ✅ |
| macOS | ✅ | - | ✅ | - | - | - |

Linux x64, ARM64, and PPC64LE builds require **glibc 2.39 or later** for the bundled SQLite library.

Minimum OS requirements: [Release files introduction](https://github.com/2dust/v2rayN/wiki/Release-files-introduction) / 最低系统要求：[发布文件介绍](https://github.com/2dust/v2rayN/wiki/Release-files-introduction)

---

## GPG Verification / GPG 签名校验

Release files are signed with GPG to verify authenticity and integrity, helping prevent mirror, ISP, or CDN hijacking.

发布文件已使用 GPG 签名，可用于校验文件真实性与完整性，预防镜像站、运营商或 CDN 劫持。

### Fingerprint / 公钥指纹

```text
3C6E F969 8F64 9F1D 292B  AABC 524D 6BFB 9760 6EAB
```
