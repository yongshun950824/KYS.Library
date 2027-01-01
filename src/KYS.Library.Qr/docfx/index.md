---
_layout: landing
---

# KYS.Library.Qr Documentation

Welcome to **KYS.Library.Qr**, an add-on to **KYS.Library** for generating QR codes in internal .NET applications.  
It draws QR codes (optionally with a centered logo) and outputs them as a bitmap, stream, Base64 string, data URI, or PNG file.

This site contains a high-level overview of the library and a full API reference automatically generated from XML documentation comments.

---

## 📦 Project Modules

### **KYS.Library.Qr.Services**

Contains the QR code generation service:

- `IQrGenerator` – the contract for drawing a QR code and converting it to different outputs.
- `QrGenerator` – the implementation, created through validated factory methods:
  - `Create(value)` / `Create(value, width, height, margin)`
  - `CreateWithLogo(value, logoPath)` / `CreateWithLogo(value, logoPath, width, height, margin, logoWidth, logoHeight)`
- Output methods: `Draw` (`SKBitmap`), `DrawAndToMemoryStream`, `DrawAndToBase64`, `DrawAndToDataUri`, and `DrawAndToFile` (PNG).

QR codes are generated with error correction level **H**, so a logo can cover the center without breaking scanning.  
All factory and output methods return a `Result` / `Result<T>` (CSharpFunctionalExtensions) instead of throwing.

---

## ⚡ Quick Example

```csharp
using KYS.Library.Qr.Services;

// Data URI, ready for an <img src="..."> tag
Result<string> dataUri = QrGenerator.Create("https://example.com")
    .Bind(qr => qr.DrawAndToDataUri());

// QR code with a logo, saved as a PNG file
Result saved = QrGenerator.CreateWithLogo("https://example.com", "logo.png")
    .Bind(qr => qr.DrawAndToFile("qr-code.png"));
```

---

## 🚀 Using This Library

Install the QR package from NuGet:

```bash
dotnet add package KYS.Library.Qr
```

Package dependencies:

- `KYS.Library`
- `SkiaSharp`
- `ZXing.Net`
- `ZXing.Net.Bindings.SkiaSharp`
- `CSharpFunctionalExtensions`

are restored automatically.

The Linux native asset is included for Linux deployments.

Alternatively, use Visual Studio's **Manage NuGet Packages** UI and search for `KYS.Library.Qr`.

---

## 📘 API Reference

Detailed class, method, and property documentation is available under the **API** section of this site.  
All content is generated automatically based on XML documentation comments in the source code.

---

## 📂 Project Structure

KYS.Library.Qr/ <br />
└── Services/

_(Classes and namespaces inside each module can be viewed through the API reference.)_

---

## 🛠 Documentation

This documentation is generated using **DocFX** and will stay updated as new XML comments are added or modified.
