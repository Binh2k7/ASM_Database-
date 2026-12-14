# SQL – chỉ cần 1 file

**Chạy duy nhất:** `ASM.sql`

File này đã gộp toàn bộ:
- Schema + sample data
- DiscountCodes
- OrderDetails.CostPrice (historical)
- 6 view cũ + 3 view mới (`vw_YearlyRevenue`, `vw_ImportByProduct`, `vw_ProfitByEmployee`)
- `usp_SearchProducts` (có `@ProductID`, `@MinPrice`, `@MaxPrice`)
- `usp_ChangePassword`
- Phân quyền: chỉ Admin có report views; Manager không SELECT được view thống kê

**Tùy chọn:** `ASM_Verification.sql` – script kiểm tra sau khi cài (không phải script tạo DB).
