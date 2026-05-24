# ShopAccPoly - Tổng quan dự án website mua bán acc game

## 1. Giới thiệu dự án

**ShopAccPoly** là ứng dụng web mua bán tài khoản game, được xây dựng theo mô hình ASP.NET Core MVC. Dự án cho phép người dùng tìm kiếm acc game đang bán, nạp số dư bằng yêu cầu thẻ cào, mua acc bằng ví nội bộ và xem thông tin đăng nhập sau khi mua thành công. Phía quản trị viên có khu vực riêng để quản lý danh mục, acc game, yêu cầu nạp thẻ và đơn mua.

Mục tiêu của dự án:

- Xây dựng một cửa hàng acc game có giao diện hiện đại, dễ sử dụng.
- Tách rõ nghiệp vụ giữa người mua và quản trị viên.
- Quản lý acc theo danh mục game, hình ảnh, giá bán và trạng thái.
- Hỗ trợ quy trình nạp tiền, mua hàng và bàn giao thông tin đăng nhập.
- Tăng độ an toàn của luồng thanh toán và dữ liệu nhạy cảm trước khi đưa vào sử dụng thực tế.

Trạng thái hiện tại:

- Đã có giao diện và controller cho các luồng chính của User và Admin.
- Đã có cơ sở dữ liệu quản lý bằng Entity Framework Core Migrations.
- Đã bổ sung bảo vệ credential của acc game và các hàng rào cho giao dịch mua.
- Dự án vẫn đang trong giai đoạn phát triển, chưa nên coi là hệ thống sẵn sàng vận hành production.

---

## 2. Bài toán sản phẩm

ShopAccPoly tập trung vào việc bán tài khoản game có sẵn. Mỗi acc là một sản phẩm riêng biệt, bao gồm:

- Mã acc.
- Danh mục game.
- Giá bán.
- Phương thức đăng nhập.
- Tài khoản và mật khẩu cần bàn giao sau khi mua.
- Ảnh đại diện và các ảnh chi tiết.
- Trạng thái đang bán, đã bán, hiển thị hoặc acc nổi bật.

Đặc thù nghiệp vụ của sản phẩm:

- Mỗi acc chỉ được bán thành công một lần.
- Thông tin đăng nhập là dữ liệu nhạy cảm, không được hiển thị trước khi người mua thanh toán thành công.
- Giao dịch mua phải đồng bộ việc trừ số dư, tạo đơn và đánh dấu acc đã bán.
- Nạp tiền hiện tại được xử lý dưới dạng yêu cầu thẻ cào để Admin duyệt thủ công.

---

## 3. Vai trò người dùng

## 3.1 Khách chưa đăng nhập

Khách có thể:

- Xem trang chủ.
- Xem danh sách acc đang bán.
- Tìm kiếm, lọc và sắp xếp acc.
- Xem chi tiết công khai của acc.
- Đăng ký hoặc đăng nhập.

Khách không thể:

- Mua acc.
- Xem số dư ví.
- Gửi yêu cầu nạp tiền.
- Xem acc đã mua hoặc thông tin đăng nhập của acc.

## 3.2 User đã đăng nhập

User có thể:

- Xem số dư và lịch sử giao dịch ví gần đây.
- Gửi yêu cầu nạp tiền bằng thẻ cào.
- Xem lịch sử yêu cầu nạp tiền.
- Mở trang xác nhận mua acc.
- Mua acc bằng số dư.
- Xem danh sách acc đã mua.
- Xem thông tin đăng nhập của acc thuộc đơn hàng của chính mình.

## 3.3 Admin

Admin có thể:

- Xem dashboard thống kê.
- Quản lý danh mục game.
- Quản lý acc game: tạo, sửa, xem chi tiết, bật/tắt hiển thị, đánh dấu nổi bật và quản lý trạng thái.
- Quản lý thẻ nạp: xem yêu cầu, duyệt hoặc từ chối.
- Xem danh sách đơn mua.

Admin không có màn hình tự nạp thẻ. Khu vực Admin chỉ xử lý yêu cầu nạp thẻ do User gửi lên.

Tài khoản Admin hiện được cấu hình cố định trong initializer:

```txt
Email: Admin123@gmail.com
Password: Admin123@
```

Khi ứng dụng khởi động, hệ thống bảo đảm tài khoản trên là Admin duy nhất; quyền Admin của tài khoản khác bị thu hồi và tài khoản Admin cũ `nquocduy454@gmail.com` bị xóa nếu còn tồn tại.

> Lưu ý quan trọng: tài khoản Admin và mật khẩu hard-code chỉ phù hợp cho mục đích học tập hoặc demo. Khi triển khai thực tế, mật khẩu phải được quản lý bằng secrets hoặc biến môi trường, không để trong mã nguồn.

---

## 4. Chức năng phía User

## 4.1 Trang chủ

Controller:

```txt
Controllers/HomeController.cs
```

Chức năng:

- Hiển thị trang giới thiệu của shop.
- Điều hướng người dùng sang danh sách acc, đăng ký, đăng nhập và các chức năng ví.

View:

```txt
Views/Home/Index.cshtml
Views/Shared/_Layout.cshtml
```

## 4.2 Xem danh sách acc game

Controller:

```txt
Controllers/GameAccountsController.cs
```

User chỉ nhìn thấy những acc thỏa mãn đồng thời các điều kiện:

```txt
IsActive == true
IsSold == false
LoginType != null
ProtectedAccountUsername != null
ProtectedAccountPassword != null
```

Các chức năng tra cứu:

- Tìm kiếm theo mã hoặc tiêu đề acc.
- Lọc theo danh mục game.
- Chỉ xem acc nổi bật.
- Sắp xếp giá tăng dần.
- Sắp xếp giá giảm dần.
- Mặc định sắp xếp theo thời điểm tạo mới nhất.

View:

```txt
Views/GameAccounts/Index.cshtml
Views/Shared/_PublicAccountCard.cshtml
```

## 4.3 Xem chi tiết acc trước khi mua

Trang chi tiết công khai hiển thị:

- Ảnh đại diện và bộ ảnh mô tả.
- Danh mục game.
- Mã acc.
- Giá bán.
- Phương thức đăng nhập.
- Mô tả và thông tin chi tiết.
- Nút mua ngay.

Trang này không hiển thị username hoặc password của acc.

View:

```txt
Views/GameAccounts/Details.cshtml
```

## 4.4 Đăng ký và đăng nhập

Controller:

```txt
Controllers/AccountController.cs
```

Hệ thống sử dụng ASP.NET Core Identity cho:

- Đăng ký tài khoản User.
- Đăng nhập bằng email và mật khẩu.
- Đăng xuất.
- Phân quyền role `User` và `Admin`.

Quy tắc mật khẩu hiện tại:

- Bắt buộc có chữ số.
- Bắt buộc có chữ thường.
- Độ dài tối thiểu 6 ký tự.
- Không bắt buộc chữ hoa.
- Không bắt buộc ký tự đặc biệt.

Sau khi đăng nhập:

- Admin được điều hướng vào khu vực quản trị.
- User thông thường được điều hướng vào danh sách acc.

## 4.5 Ví tiền và nạp tiền

Controller:

```txt
Controllers/WalletController.cs
```

Dashboard ví hiển thị:

- Số dư hiện tại.
- Tổng tiền nạp thành công.
- 10 giao dịch ví gần nhất.

User gửi yêu cầu nạp tiền bằng thẻ cào với:

- Nhà mạng: `Viettel`, `Mobifone`, `Vinaphone`.
- Mệnh giá hợp lệ: `10.000`, `20.000`, `50.000`, `100.000`, `200.000`, `500.000`.
- Serial và mã thẻ.

Quy trình hiện tại:

1. User nhập thông tin thẻ.
2. Hệ thống tạo `CardTopUpRequest` ở trạng thái `Pending`.
3. Serial và mã thẻ chỉ được lưu dưới dạng đã che (`masked`) trong model hiện tại.
4. Admin vào trang quản lý thẻ nạp và duyệt hoặc từ chối yêu cầu.
5. Nếu được duyệt, số dư User tăng và hệ thống tạo `WalletTransaction` loại `TopUp`.

Ghi chú nghiệp vụ:

- Đây là quy trình duyệt thủ công, chưa tích hợp API nhà mạng hoặc cổng thanh toán.
- Vì hệ thống chỉ lưu giá trị đã che, Admin không có đầy đủ dữ liệu để kiểm tra thẻ thủ công từ dữ liệu lưu trữ. Luồng này cần thiết kế lại nếu dùng với giao dịch thật.

View:

```txt
Views/Wallet/Index.cshtml
Views/Wallet/TopUp.cshtml
Views/Wallet/History.cshtml
```

## 4.6 Mua acc

Controller:

```txt
Controllers/CheckoutController.cs
```

Luồng mua:

1. User đã đăng nhập chọn `Mua ngay` từ trang chi tiết acc.
2. Hệ thống tải lại acc còn sẵn sàng bán và hiển thị trang xác nhận.
3. Trang xác nhận hiển thị giá, số dư hiện tại và số dư còn lại sau khi mua.
4. Khi User xác nhận, backend tải lại acc và user trong transaction.
5. Hệ thống kiểm tra acc còn đang bán, có đủ thông tin bàn giao và User đủ số dư.
6. Hệ thống trừ số dư, đánh dấu acc `IsSold = true`, tạo `Order` và tạo giao dịch ví `Purchase`.
7. User được chuyển tới trang xem acc đã mua.

Các hàng rào đang có:

- Yêu cầu đăng nhập bằng `[Authorize]`.
- POST mua có `[ValidateAntiForgeryToken]`.
- Transaction sử dụng mức cô lập `Serializable`.
- `GameAccount` và `ApplicationUser` có `RowVersion` để phát hiện xung đột cập nhật.
- Database tạo unique index theo `Orders.GameAccountId` để ngăn một acc sinh nhiều đơn mua.
- Khi xảy ra tranh chấp hoặc deadlock dự kiến, controller trả thông báo nghiệp vụ thay vì để lộ lỗi hệ thống.

View:

```txt
Views/Checkout/Buy.cshtml
```

## 4.7 Acc đã mua và bàn giao thông tin đăng nhập

Controller:

```txt
Controllers/OrdersController.cs
```

Chức năng:

- User xem danh sách đơn mua của chính mình.
- User xem chi tiết một đơn mua.
- Trang chi tiết đơn hiển thị thông tin đăng nhập sau khi controller xác minh đơn hàng thuộc đúng User đang đăng nhập.

Quy tắc bảo mật:

- Query chỉ lấy order có `ApplicationUserId` bằng user hiện tại.
- Thông tin đăng nhập được giải mã tại thời điểm bàn giao.
- Mỗi lần User mở thông tin bàn giao đều ghi audit log không chứa giá trị bí mật.

View:

```txt
Views/Orders/Index.cshtml
Views/Orders/Details.cshtml
```

---

## 5. Chức năng phía Admin

Tất cả controller Admin nằm trong:

```txt
Areas/Admin/Controllers/
```

Và được bảo vệ bằng:

```csharp
[Area("Admin")]
[Authorize(Roles = DbInitializer.AdminRole)]
```

## 5.1 Dashboard

Controller:

```txt
Areas/Admin/Controllers/DashboardController.cs
```

Thống kê:

- Tổng số acc.
- Số acc đang bán.
- Số acc đã bán.
- Số acc nổi bật.
- Số danh mục đang hoạt động.

## 5.2 Quản lý danh mục game

Controller:

```txt
Areas/Admin/Controllers/CategoriesController.cs
```

Chức năng:

- Xem danh sách danh mục.
- Tạo danh mục mới.
- Sửa tên, slug, mô tả, ảnh và trạng thái.
- Bật hoặc tắt danh mục.

Dữ liệu khởi tạo mặc định:

- Free Fire.
- Liên Quân.
- Valorant.
- CFM.

## 5.3 Quản lý acc game

Controller:

```txt
Areas/Admin/Controllers/GameAccountsController.cs
```

Chức năng:

- Xem danh sách và lọc theo danh mục hoặc trạng thái.
- Tạo acc với mã tự động dạng `MS0001`, `MS0002`, ...
- Upload ảnh đại diện và nhiều ảnh chi tiết.
- Sửa thông tin acc.
- Đánh dấu acc nổi bật.
- Bật hoặc tắt hiển thị.
- Quản lý trạng thái đã bán.
- Xem thông tin đăng nhập trong trang chi tiết Admin.

Validation an toàn đang có:

- Acc đang hiển thị để bán phải có phương thức đăng nhập.
- Acc đang hiển thị để bán phải có tài khoản và mật khẩu bàn giao.
- Khi sửa acc, Admin có thể để trống trường credential để giữ lại giá trị đã lưu.
- Form sửa không điền sẵn mật khẩu đã giải mã vào input.
- Khi Admin xem credential, hệ thống tạo audit log.

Upload hình ảnh:

- Hỗ trợ `.jpg`, `.jpeg`, `.png`, `.webp`.
- Giới hạn mỗi file tối đa 5 MB.
- Nếu đã cấu hình Cloudinary, ảnh được upload lên Cloudinary.
- Nếu chưa cấu hình Cloudinary, ảnh được lưu cục bộ vào `wwwroot/uploads/`.

## 5.4 Quản lý thẻ nạp

Controller:

```txt
Areas/Admin/Controllers/TopUpsController.cs
```

Chức năng:

- Xem danh sách yêu cầu nạp thẻ.
- Lọc theo trạng thái.
- Duyệt yêu cầu `Pending`.
- Từ chối yêu cầu `Pending`.

Khi duyệt:

- Xử lý trong transaction `Serializable`.
- Cộng số dư cho User.
- Cập nhật trạng thái request thành `Approved`.
- Ghi một `WalletTransaction` thành công.

## 5.5 Xem đơn mua

Controller:

```txt
Areas/Admin/Controllers/OrdersController.cs
```

Admin xem danh sách đơn mua gồm:

- Mã đơn.
- User mua.
- Acc đã mua.
- Danh mục game.
- Giá và thời điểm mua.

---

## 6. Công nghệ và kiến trúc

## 6.1 Công nghệ sử dụng

| Thành phần | Công nghệ |
| --- | --- |
| Backend | ASP.NET Core MVC `.NET 10` |
| ORM | Entity Framework Core `10.0.8` |
| Database | SQL Server / LocalDB trong cấu hình development |
| Xác thực và phân quyền | ASP.NET Core Identity |
| Bảo vệ credential | ASP.NET Core Data Protection |
| Lưu ảnh | Cloudinary hoặc lưu local dự phòng |
| UI | Razor Views, Tailwind CDN, CSS/JavaScript tĩnh |
| Migration | EF Core Migrations |

## 6.2 Cấu trúc thư mục chính

```txt
Areas/Admin/Controllers/    Controller riêng cho Admin
Areas/Admin/Views/          View riêng cho Admin
Controllers/                Controller phía User và public
Data/                       DbContext và initializer
Migrations/                 Lịch sử thay đổi database
Models/                     Entity lưu trong database
Services/                   Upload ảnh và bảo vệ credential
ViewModels/                 Model phục vụ giao diện
Views/                      Razor view phía User và public
wwwroot/                    CSS, JavaScript, ảnh và upload local
```

## 6.3 Routing

Route phía Admin:

```txt
/{area}/{controller}/{action}/{id?}
Ví dụ: /Admin/Dashboard/Index
```

Route mặc định:

```txt
/{controller}/{action}/{id?}
Ví dụ: /GameAccounts/Index
```

## 6.4 Khởi động ứng dụng

Khi ứng dụng bắt đầu:

1. Tạo các dịch vụ DI cho MVC, EF Core, Identity, Cloudinary và credential protection.
2. Cấu hình Data Protection key ring.
3. Cấu hình authentication cookie.
4. Map route public và Admin.
5. Gọi `DbInitializer.InitializeAsync`.
6. Tự động áp dụng migrations.
7. Chuyển credential plain text cũ sang giá trị đã được bảo vệ.
8. Tạo roles, duy trì một Admin cố định và dữ liệu danh mục mặc định.

---

## 7. Mô hình dữ liệu

## 7.1 `ApplicationUser`

Kế thừa từ Identity User và bổ sung:

| Thuộc tính | Ý nghĩa |
| --- | --- |
| `FullName` | Tên hiển thị của người dùng |
| `AvatarUrl` | Ảnh đại diện |
| `Balance` | Số dư ví |
| `CreatedAt` | Thời điểm tạo tài khoản |
| `RowVersion` | Concurrency token để bảo vệ cập nhật số dư |

Quan hệ:

- Một user có nhiều `WalletTransaction`.
- Một user có nhiều `CardTopUpRequest`.
- Một user có nhiều `Order`.

## 7.2 `GameCategory`

Lưu danh mục game:

| Thuộc tính | Ý nghĩa |
| --- | --- |
| `Name` | Tên game |
| `Slug` | Tên định danh, có unique index |
| `Description` | Mô tả |
| `ThumbnailUrl` | Ảnh danh mục |
| `IsActive` | Đang hoạt động hay đã ẩn |

## 7.3 `GameAccount`

Lưu sản phẩm acc game:

| Thuộc tính | Ý nghĩa |
| --- | --- |
| `Title` | Mã acc, là giá trị duy nhất |
| `GameCategoryId` | Danh mục game |
| `Price`, `OldPrice` | Giá bán và giá cũ |
| `Rank`, `Server` | Thông tin mô tả acc |
| `LoginType` | Phương thức đăng nhập |
| `ProtectedAccountUsername` | Username đã được bảo vệ |
| `ProtectedAccountPassword` | Password đã được bảo vệ |
| `Description`, `DetailInfo` | Nội dung giới thiệu |
| `ThumbnailUrl` | Ảnh đại diện |
| `IsSold`, `IsHot`, `IsActive` | Trạng thái acc |
| `RowVersion` | Concurrency token cho giao dịch mua |

Hai cột database cũ `AccountUsername`, `AccountPassword` được giữ tạm để chuyển dữ liệu legacy; service migration sẽ đặt chúng về `null` sau khi bảo vệ dữ liệu thành công.

## 7.4 `GameAccountImage`

Lưu hình ảnh của acc:

- Thuộc về một `GameAccount`.
- Có `ImageUrl`, `PublicId`.
- Có cờ `IsThumbnail` để phân biệt ảnh đại diện.

## 7.5 `CardTopUpRequest`

Lưu yêu cầu nạp thẻ:

| Thuộc tính | Ý nghĩa |
| --- | --- |
| `ApplicationUserId` | User gửi yêu cầu |
| `Telco` | Nhà mạng |
| `DeclaredAmount` | Mệnh giá khai báo |
| `SerialMasked`, `PinMasked` | Dữ liệu thẻ đã che |
| `Status` | `Pending`, `Approved`, `Rejected` |
| `AdminNote` | Ghi chú xử lý |
| `ProcessedAt` | Thời điểm xử lý |

## 7.6 `WalletTransaction`

Lưu biến động số dư:

| Trường | Ví dụ |
| --- | --- |
| `Type` | `TopUp`, `Purchase` |
| `Status` | `Success` |
| `Amount` | Số dương khi nạp, số âm khi mua |
| `BalanceBefore`, `BalanceAfter` | Số dư trước và sau giao dịch |
| `ReferenceCode` | Tham chiếu nạp tiền hoặc mã đơn |
| `Note` | Diễn giải ngắn |

## 7.7 `Order`

Lưu giao dịch mua acc:

| Thuộc tính | Ý nghĩa |
| --- | --- |
| `OrderCode` | Mã đơn duy nhất |
| `ApplicationUserId` | User mua |
| `GameAccountId` | Acc đã mua |
| `Amount` | Giá thanh toán |
| `Status` | Hiện tại sử dụng `Paid` |
| `CreatedAt` | Thời điểm mua |

Constraint quan trọng:

- `OrderCode` là duy nhất.
- `GameAccountId` là duy nhất trong `Orders`, vì mỗi acc chỉ được bán một lần.

---

## 8. Bảo mật và tính toàn vẹn nghiệp vụ

## 8.1 Credential acc game

Credential mới không được lưu ở dạng plain text. Hệ thống dùng:

```txt
Services/GameAccountCredentialProtector.cs
```

để `Protect` trước khi lưu và `Unprotect` chỉ khi cần bàn giao.

Data Protection key được lưu trong:

```txt
%LocalAppData%/ShopAccPoly/DataProtectionKeys
```

với application name:

```txt
ShopAccPoly
```

Nếu mất key ring, credential đã bảo vệ có thể không giải mã được. Khi triển khai, key ring phải được sao lưu và quản lý nghiêm túc.

## 8.2 Phân quyền

- Trang ví, checkout và đơn mua yêu cầu User đăng nhập.
- Tất cả trang Admin yêu cầu role `Admin`.
- Trang xem đơn của User lọc theo chính `ApplicationUserId`, ngăn xem đơn của người khác bằng cách thay đổi URL.

## 8.3 Chống giả mạo yêu cầu

Các thao tác thay đổi dữ liệu quan trọng sử dụng HTTP POST và antiforgery token:

- Đăng nhập, đăng ký và đăng xuất.
- Gửi yêu cầu nạp thẻ.
- Xác nhận mua acc.
- Admin tạo, sửa, bật/tắt, duyệt hoặc từ chối dữ liệu.

## 8.4 Chống bán trùng acc và cập nhật đồng thời

Hệ thống hiện tại sử dụng:

- Transaction `Serializable` khi mua acc.
- `RowVersion` trên acc và user.
- Unique index trên order theo acc.
- Bắt exception tranh chấp và thông báo rõ cho User.

Mục tiêu:

- Không có hai User cùng mua thành công một acc.
- Không để số dư bị trừ sai khi các request tranh chấp.

---

## 9. Cấu hình và cách chạy local

## 9.1 Yêu cầu môi trường

- .NET SDK 10.
- SQL Server LocalDB hoặc SQL Server tương thích.
- Trình duyệt web.
- Tùy chọn: tài khoản Cloudinary để lưu ảnh trên cloud.

## 9.2 Cấu hình database

Các file cấu hình:

```txt
appsettings.json
appsettings.Development.json
```

Connection string development mặc định:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ShopPoly;Trusted_Connection=True;MultipleActiveResultSets=true"
```

## 9.3 Cấu hình Cloudinary

```json
"CloudinarySettings": {
  "CloudName": "",
  "ApiKey": "",
  "ApiSecret": ""
}
```

Nếu bỏ trống các giá trị trên, hệ thống tự động lưu ảnh vào:

```txt
wwwroot/uploads/
```

## 9.4 Chạy ứng dụng

```powershell
dotnet restore
dotnet run
```

Địa chỉ theo `launchSettings.json`:

```txt
http://localhost:5072
https://localhost:7100
```

Ứng dụng tự áp dụng migration khi khởi động. Sau migration bảo mật credential, cần chạy phiên bản ứng dụng mới để service startup thực hiện chuyển đổi dữ liệu legacy.

---

## 10. Migration database hiện có

| Migration | Nội dung |
| --- | --- |
| `20260519055225_InitialCreate` | Tạo schema ban đầu cho Identity, danh mục, acc và ảnh |
| `20260519070302_AddUniqueGameAccountCode` | Thêm ràng buộc unique cho mã acc |
| `20260523045305_AddUserWalletTopUpsAndOrders` | Thêm ví, yêu cầu nạp thẻ và đơn mua |
| `20260524123441_ProtectCredentialsAndPurchaseConcurrency` | Thêm credential được bảo vệ, concurrency token và unique ownership order |

---

## 11. Những điểm dự án đang làm tốt

- Đã tách khu vực Admin và User rõ ràng.
- Đã có flow từ xem acc đến nạp tiền, mua acc và bàn giao.
- Đã sử dụng Identity và role authorization.
- Đã có database migrations và các quan hệ entity rõ ràng.
- Đã ẩn credential khỏi giao diện công khai.
- Đã bổ sung bảo vệ credential và xử lý mua đồng thời.
- Đã có cơ chế lưu ảnh local dự phòng khi chưa cấu hình Cloudinary.

---

## 12. Hạn chế và công việc cần tiếp tục

Dự án đã có nền tảng cho demo và phát triển tiếp, nhưng còn các điểm cần xử lý nghiêm túc trước khi sử dụng với tiền và acc thật.

## 12.1 Admin đang được hard-code trong source

Hiện tại email Admin và mật khẩu được hard-code theo yêu cầu nghiệp vụ hiện tại. Đây là rủi ro cao nếu mã nguồn được đưa lên repository hoặc triển khai production.

Cần làm:

- Chuyển credential seed Admin sang secret hoặc environment variable.
- Bắt buộc đổi mật khẩu lần đầu hoặc tạo Admin qua quy trình riêng.
- Bật lockout và xác thực hai lớp cho Admin nếu đưa vào môi trường thật.

## 12.2 Quy trình nạp thẻ chưa đủ để xử lý thẻ thật

User gửi serial và mã thẻ nhưng hệ thống chỉ lưu dữ liệu đã che. Admin không thể kiểm tra đầy đủ thẻ từ dữ liệu đã lưu.

Cần làm:

- Tích hợp cổng thanh toán hoặc nhà cung cấp thẻ chính thức; hoặc
- Mã hóa dữ liệu thẻ để một worker xử lý một lần, kèm quy trình xóa secret và audit.

## 12.3 Đơn hàng chưa lưu snapshot bàn giao

Trang acc đã mua đang đọc credential từ entity `GameAccount`. Nếu Admin sửa credential sau khi bán, dữ liệu User nhìn thấy có thể thay đổi theo.

Cần làm:

- Lưu snapshot thông tin bàn giao đã được bảo vệ ngay trên `Order` khi mua thành công.
- Không để đơn đã thanh toán phụ thuộc vào dữ liệu kho có thể bị sửa.

## 12.4 Admin vẫn có thể thay đổi trạng thái acc đã bán

Giao diện quản lý hiện có thao tác thay đổi `IsSold`. Nghiệp vụ cần khóa acc đã có order thành công để tránh mở bán lại cùng một credential.

Cần làm:

- Chặn đưa `IsSold` về `false` nếu acc đã có order `Paid`.
- Thêm lịch sử thao tác Admin.

## 12.5 Giá checkout có thể thay đổi trước khi User xác nhận

Backend lấy giá mới nhất khi POST mua. Điều này an toàn hơn việc tin giá từ client, nhưng User có thể đang xác nhận trên màn hình cũ nếu Admin vừa thay giá.

Cần làm:

- Mang theo version hoặc giá đã xác nhận.
- Nếu giá thay đổi, yêu cầu User xác nhận lại trước khi trừ tiền.

## 12.6 Chưa có bộ test tự động

Chưa có test project trong mã nguồn hiện tại.

Cần bổ sung:

- Unit test cho validation và credential protector.
- Integration test cho mua đồng thời.
- Test truy cập đơn hàng sai User.
- Test duyệt nạp tiền lặp lại.
- Test migration và backfill credential.

---

## 13. Định hướng phát triển tiếp theo

Thứ tự đề xuất:

1. Khởi động lại ứng dụng bằng build mới và kiểm tra migration credential đã được áp dụng, chuyển đổi đúng.
2. Viết integration test cho mua acc và nạp tiền.
3. Lưu snapshot credential theo order.
4. Khóa nghiệp vụ acc đã bán không thể mở bán lại.
5. Xử lý xác nhận lại nếu giá thay đổi ở checkout.
6. Thiết kế lại quy trình nạp thẻ theo cổng thanh toán hoặc xử lý secret hợp lệ.
7. Chuyển Admin secret và Cloudinary secret sang cấu hình bảo mật khi deploy.
8. Cải thiện audit, monitoring và xử lý lỗi.

---

## 14. Tóm tắt cho người mới tiếp cận

ShopAccPoly là website ASP.NET Core MVC bán tài khoản game. User đăng ký hoặc đăng nhập, xem acc đang bán, gửi yêu cầu nạp tiền, dùng số dư để mua acc và xem thông tin đăng nhập sau khi mua. Admin quản lý danh mục, kho acc, yêu cầu nạp thẻ và đơn mua trong một Area riêng.

Dự án đang tập trung giải quyết các bài toán quan trọng của một shop acc: bảo vệ tài khoản và mật khẩu bàn giao, ngăn bán trùng một acc, đồng thời giữ tính toàn vẹn khi trừ số dư. Phiên bản hiện tại đã có các lớp bảo vệ cơ bản, nhưng vẫn cần hoàn thiện thanh toán thẻ, snapshot đơn hàng, chính sách Admin và test tự động trước khi đưa vào vận hành thật.
