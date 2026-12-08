# Buổi 04 – Cây

Họ tên: Đặng Thị Nhật Linh · MSV: 12425077

## Bài đã làm

### Chương 6 (6.7.2. Bài tập áp dụng): bài 1, 2, 3, 4, 5, 6, 7, 8
- Bài 1: Cài đặt thuật toán đếm số nút trên cây nhị phân
- Bài 2: Cài đặt thuật toán tính tổng giá trị các nút trên cây nhị phân
- Bài 3: Cài đặt thuật toán hiển thị giá trị các nút trên cây nhị phân
- Bài 4: Cài đặt thuật toán hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân
- Bài 5: Cài đặt thuật toán đếm giá trị các nút có giá trị chẵn trên cây nhị phân
- Bài 6: Cài đặt thuật toán đếm số con của một nút trên cây nhị phân
- Bài 7: Cài đặt thuật toán hiển thị giá trị các nút trên cây con trái của cây nhị phân
- Bài 8: Cài đặt thuật toán duyệt cây nhị phân theo các thứ tự (NLR, LNR, LRN)

### Phần 4 (4.3. Bài tập tự thực hành): bài 3, 4, 5, 6, 7, 8
- Bài 3: Cài đặt giải thuật đếm số nút trên cây nhị phân (`Count`)
- Bài 4: Cài đặt thuật toán hiển thị giá trị các nút trên cây nhị phân theo NLR, LNR, LRN
- Bài 5: Cài đặt giải thuật tính tổng giá trị các nút (`Sum`)
- Bài 6: Cài đặt giải thuật in ra các giá trị chẵn (`PrintEven`)
- Bài 7: Cài đặt giải thuật đếm số nút có giá trị chẵn (`CountEven`)
- Bài 8: Cài đặt giải thuật hiển thị các giá trị nằm trên cây con trái của gốc theo thứ tự LNR (`PrintLeftSubtree`)

## Cách chạy
```
dotnet run --project Buoi04_Cay
```

## Kết quả chạy
```
===Bai1Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
So nut tren cay: 4
===Bai2Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Tong gia tri cac nut: 23
===Bai3Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Cac nut tren cay: 10 4 2 7
===Bai4Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Cac nut co gia tri chan: 10 4 2
===Bai5Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
So nut co gia tri chan: 3
===Bai6Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut can dem con: 10
Nut 10 co 2 con
===Bai7Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Cac nut tren cay con trai: 4 2
===Bai8Chuong6===
Nhap gia tri nut (-1 la khong co nut): 10
Nhap gia tri nut (-1 la khong co nut): 4
Nhap gia tri nut (-1 la khong co nut): 2
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): 7
Nhap gia tri nut (-1 la khong co nut): -1
Nhap gia tri nut (-1 la khong co nut): -1
NLR: 10 4 2 7
LNR: 2 4 10 7
LRN: 2 4 7 10

=== PHAN B: NHAP CAY BST CHO PHAN 4 (4.3) ===
Nhap so luong nut n: 4
Nhap gia tri nut thu 1: 10
Nhap gia tri nut thu 2: 4
Nhap gia tri nut thu 3: 2
Nhap gia tri nut thu 4: 7

=== Bai 3 Phan 4 (Count) ===
Tong so nut tren cay: 4

=== Bai 4 Phan 4 (NLR, LNR, LRN) ===
NLR (Pre-order): 10 4 2 7
LNR (In-order): 2 4 7 10
LRN (Post-order): 2 7 4 10

=== Bai 5 Phan 4 (Sum) ===
Tong gia tri cac nut: 23

=== Bai 6 Phan 4 (PrintEven) ===
Cac gia tri chan (NLR): 10 4 2

=== Bai 7 Phan 4 (CountEven) ===
So nut co gia tri chan: 3

=== Bai 8 Phan 4 (PrintLeftSubtree) ===
Cac gia tri thuoc cay con trai (LNR): 2 4 7
```
````[cite: 1, 2]



