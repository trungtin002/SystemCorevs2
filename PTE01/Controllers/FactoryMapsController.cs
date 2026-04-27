using Azure;
using Azure.AI.FormRecognizer.DocumentAnalysis;
using Microsoft.Azure.CognitiveServices.Vision.Face.Models;
using Microsoft.Azure.CognitiveServices.Vision.Face;
using Model.Dao;
using Model.EF;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace PTE01.Controllers
{
    public class FactoryMapsController : Controller
    {
        public ActionResult Index()
        {
            var model = new FactoryMapsDao().GetListFactoryMaps();
            return View(model);
        }
        [HttpPost]
        public ActionResult CreateMap(FactoryMaps map, HttpPostedFileBase ImgMap)
        {
            var model = new FactoryMapsDao().Insert(map, ImgMap);
            if (model)
            {
                TempData["Message"] = "1: Thao tác thành công!!";
            }
            else
            {
                TempData["Message"] = "0: Thao tác thất bại!!";
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult EditMap(FactoryMaps map, HttpPostedFileBase ImgMap)
        {
            var model = new FactoryMapsDao().Edit(map, ImgMap);
            if (model > 0)
            {
                TempData["Message"] = "1: Thao tác thành công!!";
            }
            else
            {
                TempData["Message"] = "0: Thao tác thất bại!!";
            }
            return RedirectToAction("DetailMap", new { Id = model });
        }
        [HttpGet]
        public ActionResult DetailMap(long Id)
        {
            var model = new FactoryMapsDao().Detail(Id);
            ViewBag.Devices = new PersonalDao().ListUserOnline();
            ViewBag.MapDevice = new MapDeviceDao().GetIndexScale(Id);
            return View(model);
        }
        [HttpPost]
        public ActionResult DeleteMap(long Id)
        {
            var model = new FactoryMapsDao().DeleteMap(Id);
            if (model)
            {
                TempData["Message"] = "1: Thao tác thành công!!";
            }
            else
            {
                TempData["Message"] = "0: Thao tác thất bại!!";
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult CreateScale(MapDevice map)
        {
            var model = new MapDeviceDao().Insert(map);
            if (model > 0)
            {
                TempData["Message"] = "1: Thao tác thành công!!";
            }
            else
            {
                TempData["Message"] = "0: Thao tác thất bại!!";
            }
            return RedirectToAction("DetailMap", new { Id = map.MapId });
        }
        [HttpGet]
        public ActionResult DetailDevice(long Id)
        {
            var model = new MapDeviceDao().ViewDetail(Id);
            ViewBag.Devices = new PersonalDao().ListUserOnline();
            return PartialView("_DetailDevicePartial", model);
        }
        [HttpPost]
        public ActionResult EditDevice(string device, string Ip, long mapId, long Id)
        {
            var model = new MapDeviceDao().Edit(device, Ip, Id);
            if (model > 0)
            {
                TempData["Message"] = "1: Thao tác thành công!!";
            }
            else
            {
                TempData["Message"] = "0: Thao tác thất bại!!";
            }
            return RedirectToAction("DetailMap", new { Id = mapId });
        }
        [HttpPost]
        public ActionResult DeleteDevice(long Id, long mapId)
        {
            var model = new MapDeviceDao().Delete(Id, mapId);
            if (model > 0)
            {
                TempData["Message"] = "1: Thao tác thành công!!";
            }
            else
            {
                TempData["Message"] = "0: Thao tác thất bại!!";
            }
            return RedirectToAction("DetailMap", new { Id = mapId });
        }
        [HttpGet]
        public async Task<ActionResult> ProcessImage()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> ProcessImage(HttpPostedFileBase file)
        {
            if (file == null) return View();

            string endpoint = "https://testingsystempte.cognitiveservices.azure.com/";
            string key = "10mWmOfLjvYzrqQbnTMftFaGsusCJPvjdVg7Phpo2taFsXz0zNURJQQJ99CCAC3pKaRXJ3w3AAALACOGfDIq";

            var client = new DocumentAnalysisClient(new Uri(endpoint), new AzureKeyCredential(key));

            using (var stream = file.InputStream)
            {
                // Model "prebuilt-layout" bóc tách cả bảng, đoạn văn và tiêu đề
                var operation = await client.AnalyzeDocumentAsync(WaitUntil.Completed, "prebuilt-layout", stream);
                var result = operation.Value;

                // 1. Lấy dữ liệu Bảng (như hiện tại)
                var allTables = new List<string[][]>();
                foreach (var table in result.Tables)
                {
                    string[][] tableGrid = new string[table.RowCount][];
                    for (int i = 0; i < table.RowCount; i++) tableGrid[i] = new string[table.ColumnCount];
                    foreach (var cell in table.Cells) tableGrid[cell.RowIndex][cell.ColumnIndex] = cell.Content;
                    allTables.Add(tableGrid);
                }

                // 2. Lấy dữ liệu ngoài bảng (Các đoạn văn bản tự do)
                // Chúng ta lấy result.Content và tách theo dòng để dễ hiển thị
                ViewBag.FullContent = result.Content;

                return View(allTables);
            }


        }
        public async Task<ActionResult> ProcessFace(HttpPostedFileBase file)
        {
            if (file == null) return View();

            string endpoint = "https://detect-face123.cognitiveservices.azure.com/";
            string key = "1b5zPUTz3FmnW173URS4Nyfq69lidOnZSmGvXI5XS8tguJJElWd1JQQJ99CCAC3pKaRXJ3w3AAAKACOGOyid";

            // Khởi tạo FaceClient
            IFaceClient client = new FaceClient(new ApiKeyServiceClientCredentials(key)) { Endpoint = endpoint };

            // Chọn các thuộc tính cần nhận diện
            IList<FaceAttributeType> faceAttributes = new List<FaceAttributeType> {
        FaceAttributeType.Gender,
        FaceAttributeType.Age,
        FaceAttributeType.Emotion
    };

            using (Stream imageStream = file.InputStream)
            {

                var detectedFaces = await client.Face.DetectWithStreamAsync(
                    imageStream,
                    returnFaceId: true,
                    returnFaceAttributes: faceAttributes,
                    detectionModel: DetectionModel.Detection01 
                );

                // Chuyển kết quả sang danh sách đơn giản để hiển thị
                var results = detectedFaces.Select(f => new
                {
                    Age = f.FaceAttributes.Age,
                    Gender = f.FaceAttributes.Gender,
                    Happiness = f.FaceAttributes.Emotion.Happiness * 100 
                }).ToList();

                return View(results);
            }
        }
        [HttpPost]
        public async Task<JsonResult> DetectFaceFromCamera(string base64Image)
        {
            try
            {
                // Chuyển chuỗi Base64 thành byte array
                var base64Data = base64Image.Split(',')[1];
                byte[] imageBytes = Convert.FromBase64String(base64Data);

                string endpoint = "https://detect-face123.cognitiveservices.azure.com/";
                string key = "1b5zPUTz3FmnW173URS4Nyfq69lidOnZSmGvXI5XS8tguJJElWd1JQQJ99CCAC3pKaRXJ3w3AAAKACOGOyid";

                IFaceClient client = new FaceClient(new ApiKeyServiceClientCredentials(key)) { Endpoint = endpoint };

                IList<FaceAttributeType> faceAttributes = new List<FaceAttributeType> {
            FaceAttributeType.Gender, FaceAttributeType.Age, FaceAttributeType.Emotion
        };

                using (Stream stream = new MemoryStream(imageBytes))
                {
                    var detectedFaces = await client.Face.DetectWithStreamAsync(
                        stream,
                        returnFaceAttributes: faceAttributes,
                        detectionModel: DetectionModel.Detection01
                    );

                    var results = detectedFaces.Select(f => new {
                        Age = f.FaceAttributes.Age,
                        Gender = f.FaceAttributes.Gender.ToString(),
                        Emotion = f.FaceAttributes.Emotion.Happiness > 0.5 ? "Hạnh phúc" : "Bình thường"
                    }).ToList();

                    return Json(new { success = true, data = results });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }

        }
        private readonly string endpoint = "https://detect-face123.cognitiveservices.azure.com/";
        private readonly string key = "1b5zPUTz3FmnW173URS4Nyfq69lidOnZSmGvXI5XS8tguJJElWd1JQQJ99CCAC3pKaRXJ3w3AAAKACOGOyid";
        [HttpPost]
        public async Task<JsonResult> VerifyFace(string base64Camera, string targetUrl)
        {
            try
            {
                IFaceClient client = new FaceClient(new ApiKeyServiceClientCredentials(key)) { Endpoint = endpoint };

                byte[] camBytes = Convert.FromBase64String(base64Camera.Split(',')[1]);
                Guid? camFaceId = await GetFaceIdFromStream(client, new MemoryStream(camBytes));

                string localPath = Server.MapPath("~/Content/Images/nhan-vien-mau.jpg");
                Guid? targetFaceId = await GetFaceIdFromStream(client, System.IO.File.OpenRead(localPath));

                if (camFaceId == null || targetFaceId == null)
                    return Json(new { success = false, message = "Không tìm thấy mặt trong ảnh!" });

                var result = await client.Face.VerifyFaceToFaceAsync((Guid)camFaceId, (Guid)targetFaceId);

                return Json(new
                {
                    success = true,
                    isIdentical = result.IsIdentical,
                    confidence = result.Confidence
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }); 
            }
        }
        private async Task<Guid?> GetFaceIdFromStream(IFaceClient client, Stream stream)
        {
            var faces = await client.Face.DetectWithStreamAsync(
                stream,
                returnFaceId: true,
                recognitionModel: RecognitionModel.Recognition04, 
                detectionModel: DetectionModel.Detection03
            );
            return faces.FirstOrDefault()?.FaceId;
        }
        public ActionResult Face()
        {
            return View();
        }
    }
}
