// OpenCvSharp kütüphanesini kullanacağımızı belirtiyoruz
using OpenCvSharp;
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Kamera açılıyor...");

        // 1. Kamera Görüntüsünü Al
        // 0 = Varsayılan web kamerası
        VideoCapture camera = new VideoCapture(0);

        if (!camera.IsOpened())
        {
            Console.WriteLine("HATA: Kamera açılamadı!");
            Console.WriteLine("Sanal makinenin (VM) kameraya erişim izni olduğundan emin misin?");
            Console.ReadKey();
            return;
        }

        // 2. Yüz Tanıma Modelini (Cascade) Yükle
        // Bu dosyanın .exe ile aynı klasörde olması lazım (Adım 2'de bunu sağladık)
        CascadeClassifier faceCascade = new CascadeClassifier("haarcascade_frontalface_default.xml");

        if (faceCascade.Empty())
        {
            Console.WriteLine("HATA: Yüz tanıma modeli (haarcascade_frontalface_default.xml) yüklenemedi!");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Kamera açıldı. Yüzler aranıyor...");
        Console.WriteLine("Kapatmak için açılan pencereye odaklanıp 'q' tuşuna basın.");

        // Kameradan gelen görüntüyü göstereceğimiz pencereyi oluştur
        Window cameraWindow = new Window("Kamera | Cikis icin 'q'ya basin");

        // 3. Sonsuz Döngü (Kameradan kareleri oku)
        using (Mat frame = new Mat()) // 'Mat', OpenCV'de bir resim/kare demektir
        {
            while (true)
            {
                // Kameradan bir sonraki kareyi 'frame' değişkenine oku
                camera.Read(frame);

                // Kameradan görüntü gelmediyse (kamera kapandıysa vb.) döngüden çık
                if (frame.Empty())
                    break;

                // 4. Yüz Tanıma
                // Tanıma işlemi gri tonlamalı resimde daha hızlı çalışır
                using (Mat grayFrame = new Mat())
                {
                    Cv2.CvtColor(frame, grayFrame, ColorConversionCodes.BGR2GRAY);
                    Cv2.EqualizeHist(grayFrame, grayFrame); // Kontrastı artır

                    // Modeli kullanarak resimdeki yüzlerin koordinatlarını bul
                    Rect[] faces = faceCascade.DetectMultiScale(
                        image: grayFrame,
                        scaleFactor: 1.1, // Algılama ölçeği
                        minNeighbors: 5,  // Bir yüzü doğrulamak için kaç komşu gerektiği
                        flags: HaarDetectionTypes.DoRoughSearch | HaarDetectionTypes.ScaleImage,
                        minSize: new Size(30, 30) // Aranacak en küçük yüz boyutu
                    );

                    // 5. Bulunan Yüzleri Çiz
                    foreach (Rect face in faces)
                    {
                        // Bulunan her yüzün etrafına yeşil bir dikdörtgen çiz
                        Cv2.Rectangle(
                            img: frame,
                            rect: face,
                            color: Scalar.Green,
                            thickness: 2
                        );
                    }
                }

                // 6. Görüntüyü Pencerede Göster
                cameraWindow.ShowImage(frame);

                // 'q' tuşuna basılırsa döngüden çık ve programı kapat
                int key = Cv2.WaitKey(1); // 1 milisaniye bekle
                if (key == 'q' || key == 'Q')
                {
                    break;
                }
            }
        }

        // 7. Temizlik
        camera.Release();
        cameraWindow.Close();
        Console.WriteLine("Program sonlandırıldı.");
    }
}
