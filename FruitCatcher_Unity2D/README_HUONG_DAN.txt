GAME HUNG TRAI CAY - UNITY 2D
==============================

GOI NAY BAO GOM
- FruitCatcherGame.cs: Tao giao dien, quan ly diem/mang, sinh trai cay va bom.
- BasketPlayer.cs: Dieu khien gio hung trai cay.
- FallingItem.cs: Xu ly trai cay/bom roi va va cham.

CACH SU DUNG
1. Mo Unity Hub.
2. Tao project moi, chon template 2D (Built-in/2D Core).
3. Trong thu muc Assets cua project, tao thu muc Scripts.
4. Copy 3 file .cs trong Assets/Scripts cua goi nay vao thu muc Scripts cua project.
5. Mo Unity, cho Unity import va bien dich script.
6. Trong Hierarchy, nhan chuot phai > Create Empty.
7. Doi ten object thanh GameController.
8. Chon GameController > Add Component > FruitCatcherGame.
9. Bam Play.

LƯU Ý
- Game tu tao camera (neu chua co), gio, vat the, giao dien, nut Start va Restart khi bam Play.
- Khong can tu tao Prefab, Canvas hay Text bang tay.
- Dieu khien bang A/D hoac mui ten trai/phai.
- Bam Play trong Unity de choi; click nut BAT DAU tren man hinh.
- De dung Input.GetKey voi cac phien ban Unity moi: vao Edit > Project Settings > Player
  > Other Settings > Active Input Handling, chon Both hoac Input Manager (Old).
  Neu Unity yeu cau restart Editor, hay dong/mo lai project.
- Project dung UI Text co san cua UnityEngine.UI, khong can cai TextMeshPro.
- Neu Unity bao loi API FindObjectOfType cu, day la canh bao o mot so phien ban, khong phai loi bien dich.

THONG SO GAME
- 3 mang.
- Hứng trái cây: cong 10-30 diem.
- Bom co xac suat xuat hien khoang 22%.
- Toc do roi va tan suat xuat hien tang dan theo diem.

NEU KHONG CHAY
- Kiem tra Console (Window > General > Console).
- Dam bao ten file trung ten class.
- Dam bao 3 file nam trong Assets/Scripts.
- Kiem tra Active Input Handling nhu huong dan tren.
