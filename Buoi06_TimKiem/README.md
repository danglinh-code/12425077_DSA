# Buổi 06 – Tìm kiếm

Họ tên: Đặng Thị Nhật Linh · MSV: 12425077

## Bài đã làm
Chương 8 (8.9.2. Bài tập áp dụng): bài 1, 2.
Phần 5 (5.3. Bài tập tự thực hành): bài 5, 6.

## Cách chạy
```
dotnet run --project Buoi06_TimKiem
```

## Kết quả chạy
```
=== Bai 1 - Chuong 8 (Quan ly danh ba) ===

1. Nhap danh sach nguoi dung
2. Hien thi danh sach
3. Tim kiem tuan tu (theo ten hoac SDT)
4. Sap xep danh ba theo ten
5. Tim kiem nhi phan theo ten
6. Them nguoi dung
7. Xoa nguoi dung
0. Thoat Bai 1
Chon: 1
Nhap so luong nguoi dung: 2
Nguoi dung thu 1:
  Ten: Minh
  So dien thoai: 0912345678
Nguoi dung thu 2:
  Ten: An
  So dien thoai: 0987654321

1. Nhap danh sach nguoi dung
2. Hien thi danh sach
3. Tim kiem tuan tu (theo ten hoac SDT)
4. Sap xep danh ba theo ten
5. Tim kiem nhi phan theo ten
6. Them nguoi dung
7. Xoa nguoi dung
0. Thoat Bai 1
Chon: 5
Nhap ten can tim (nhi phan): An
Tim thay tai vi tri 0: An - 0987654321

1. Nhap danh sach nguoi dung
2. Hien thi danh sach
3. Tim kiem tuan tu (theo ten hoac SDT)
4. Sap xep danh ba theo ten
5. Tim kiem nhi phan theo ten
6. Them nguoi dung
7. Xoa nguoi dung
0. Thoat Bai 1
Chon: 0

=== Bai 2 - Chuong 8 (Quan ly sinh vien bang BST) ===

1. Them sinh vien vao cay BST
2. Tim kiem sinh vien theo MaSV
3. Xoa sinh vien theo MaSV
4. Hien thi danh sach tang dan theo MaSV (LNR)
0. Thoat Bai 2
Chon: 1
  Ma SV: SV02
  Ten SV: Tran Binh
  Diem TB: 7.8

1. Them sinh vien vao cay BST
2. Tim kiem sinh vien theo MaSV
3. Xoa sinh vien theo MaSV
4. Hien thi danh sach tang dan theo MaSV (LNR)
0. Thoat Bai 2
Chon: 1
  Ma SV: SV01
  Ten SV: Le An
  Diem TB: 8.5

1. Them sinh vien vao cay BST
2. Tim kiem sinh vien theo MaSV
3. Xoa sinh vien theo MaSV
4. Hien thi danh sach tang dan theo MaSV (LNR)
0. Thoat Bai 2
Chon: 4
MaSV | Ten SV | DiemTB
SV01 | Le An | 8.5
SV02 | Tran Binh | 7.8

1. Them sinh vien vao cay BST
2. Tim kiem sinh vien theo MaSV
3. Xoa sinh vien theo MaSV
4. Hien thi danh sach tang dan theo MaSV (LNR)
0. Thoat Bai 2
Chon: 2
Nhap MaSV can tim: SV01
Tim thay: SV01 | Le An | 8.5

1. Them sinh vien vao cay BST
2. Tim kiem sinh vien theo MaSV
3. Xoa sinh vien theo MaSV
4. Hien thi danh sach tang dan theo MaSV (LNR)
0. Thoat Bai 2
Chon: 0

=== Bai 5 - Phan 5 (Tim kiem trong day so) ===
Nhap so phan tu n: 5
arr[0] = 12
arr[1] = 4
arr[2] = 9
arr[3] = 2
arr[4] = 7
Nhap gia tri X can tim: 9
Linear Search: Tim thay 9 tai vi tri 2
Mang sau khi sap xep tang dan de tim nhi phan: 2 4 7 9 12
Binary Search: Tim thay 9 tai vi tri 3 (tren mang da sap xep)

=== Bai 6 - Phan 5 (Quan ly sinh vien + BST) ===
Nhap so sinh vien n: 2
Sinh vien thu 1:
  Ma SV: SV02
  Ten: Hoa
  Ngay sinh: 10/03/2006
  Que quan: Hung Yen
  Lop: 124251
  Diem TB: 6.5
Sinh vien thu 2:
  Ma SV: SV01
  Ten: Nam
  Ngay sinh: 15/09/2006
  Que quan: Hai Duong
  Lop: 124251
  Diem TB: 8.2

Danh sach sinh vien co DiemTB > 7:
MaSV | Ten | Ngay sinh | Que quan | Lop | DiemTB
SV01 | Nam | 15/09/2006 | Hai Duong | 124251 | 8.2

Cay BST sinh vien (duyet LNR tang dan theo MaSV):
MaSV | Ten | Ngay sinh | Que quan | Lop | DiemTB
SV01 | Nam | 15/09/2006 | Hai Duong | 124251 | 8.2
SV02 | Hoa | 10/03/2006 | Hung Yen | 124251 | 6.5

Nhap MaSV can tim nhanh trong cay BST: SV01
Tim thay sinh vien:
MaSV | Ten | Ngay sinh | Que quan | Lop | DiemTB
SV01 | Nam | 15/09/2006 | Hai Duong | 124251 | 8.2
```