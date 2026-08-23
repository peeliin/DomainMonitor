# Domain Monitor

Domain ve SSL sertifikalarının başlangıç-bitiş tarihlerini takip eden ASP.NET Core MVC projesidir.

## Özellikler

- Domain ekleme ve silme
- Domain başlangıç ve bitiş tarihlerini görüntüleme
- SSL başlangıç ve bitiş tarihlerini görüntüleme
- Hangfire ile arka plan kontrolü
- Kontrol sıklığını saatlik veya günlük ayarlama
- Manuel olarak anlık kontrol başlatma
- Hangfire Dashboard üzerinden job durumlarını izleme

## Kullanılan Teknolojiler

- ASP.NET Core MVC
- .NET 8
- Entity Framework Core
- SQL Server
- Hangfire
- Onion Architecture

## Katmanlar

- DomainMonitor.Domain
- DomainMonitor.Application
- DomainMonitor.Infrastructure
- DomainMonitor.Web
