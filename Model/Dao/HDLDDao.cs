using Model.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using PagedList;
using Model.View;

namespace Model.Dao
{
    public class HDLDDao
    {
        private readonly DataAccess db = null;

        public HDLDDao()
        {
            db = new DataAccess();
        }

        public string Insert(HDLD item)
        {
            item.CreateDate = DateTime.Now;
            db.HDLDs.Add(item);
            db.SaveChanges();
            return item.ID;
        }

        public bool Delete(string id)
        {
            try
            {
                var item = db.HDLDs.Find(id);
                if (item != null)
                {
                    db.HDLDs.Remove(item);
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public HDLD ViewDetail(string id)
        {
            return db.HDLDs.Find(id);
        }

        public bool checkHDLD(string maNV)
        {
            var count = db.HDLDs.AsNoTracking().Count(x => x.IDPer == maNV && x.TypeH != 4 && x.TypeH != 5 && x.TypeH != 7);
            return count > 0;
        }

        public List<HDLD> ListAll()
        {
            return db.HDLDs.AsNoTracking().OrderByDescending(x => x.CreateDate).ToList();
        }

        public List<HDLD> ViewList(string maNV)
        {
            return db.HDLDs.AsNoTracking().Where(x => x.IDPer == maNV).OrderByDescending(x => x.StartDate).ToList();
        }

        public IEnumerable<HDLDView1> Search1(string searchString, int page, int pageSize)
        {
            // LEFT JOIN với HDLDTypes để lấy tên loại HĐ và thông tin người ký
            var query = from a in db.HDLDs.AsNoTracking()
                        join b in db.Personals.AsNoTracking() on a.IDPer equals b.ID
                        join t in db.HDLDTypes.AsNoTracking() on a.TypeH equals t.ID into typeJoin
                        from typeInfo in typeJoin.DefaultIfEmpty()
                        orderby a.CreateDate descending
                        select new HDLDView1
                        {
                            ID = a.ID,
                            IDPer = a.IDPer,
                            NamePer = b.Name,
                            StartDate = a.StartDate,
                            EndDate = a.EndDate,
                            TypeH = a.TypeH,
                            TypeName = typeInfo != null ? typeInfo.Name : null,
                            SignerName = typeInfo != null ? typeInfo.SignerName : null,
                            SignerPosition = typeInfo != null ? typeInfo.PositionName : null,
                        };

            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(x => x.IDPer.Contains(searchString) || x.NamePer.Contains(searchString) || x.ID.Contains(searchString));
            }

            return query.ToPagedList(page, pageSize);
        }

        public HDLDDetail FullDetail(string id)
        {
            var query = from a in db.HDLDs.AsNoTracking()
                        join b in db.Personals.AsNoTracking() on a.IDPer equals b.ID
                        join c in db.Positions.AsNoTracking() on b.IDPosition equals c.ID
                        join d in db.Citys.AsNoTracking() on b.CMNDPlace equals d.ID
                        join t in db.HDLDTypes.AsNoTracking() on a.TypeH equals t.ID into typeJoin
                        from typeInfo in typeJoin.DefaultIfEmpty()
                        where a.ID == id
                        select new HDLDDetail
                        {
                            ID = a.ID,
                            IDPer = a.IDPer,                                           // Mã NV → «MSNV»
                            StartDate = a.StartDate,
                            EndDate = a.EndDate,
                            TypeH = a.TypeH,
                            TypeName = typeInfo != null ? typeInfo.Name : null,        // Tên loại HĐ → «typeHD»
                            BasicS = a.BasicS,
                            ChucVu = c.Name,
                            CreateDate = a.CreateDate,
                            DiaChi = b.Address,
                            HoTen = b.Name,
                            NgayCap = b.CMNDDate,
                            NgaySinh = b.Birthday,
                            NoiCap = d.Name,
                            BornPlace = b.Address,                             // Quê quán → «bornplace»
                            PerformanceS = a.PerformanceS,
                            SoCMND = b.CMNDCode,
                            SignerName = typeInfo != null ? typeInfo.SignerName : null,
                            SignerPosition = typeInfo != null ? typeInfo.PositionName : null,
                            PhoneNumber = b.Phone,
                            CurLocation = b.Address2 != null? b.Address2 : null,
                        };

            return query.FirstOrDefault();
        }
        /// <summary>
        /// Engine gộp các run text liên tiếp nếu chúng chứa placeholder bị tách (split-run).
        /// Giữ nguyên hoàn toàn cấu trúc XML, các thẻ Tab (<w:tab/>), xuống dòng (<w:br/>) và các run khác.
        /// </summary>
        public string CleanSplitPlaceholders(string xmlContent, Dictionary<string, string> replacements)
        {
            return System.Text.RegularExpressions.Regex.Replace(
                xmlContent,
                @"(<w:p(?:\s[^>]*)?>)(.*?)(</w:p>)",
                paragraphMatch =>
                {
                    string pStart = paragraphMatch.Groups[1].Value;
                    string pBody = paragraphMatch.Groups[2].Value;
                    string pEnd = paragraphMatch.Groups[3].Value;

                    // Lấy tất cả các run trong paragraph
                    var runMatches = System.Text.RegularExpressions.Regex.Matches(
                        pBody, @"<w:r(?:\s[^>]*)?>.*?</w:r>", System.Text.RegularExpressions.RegexOptions.Singleline);

                    if (runMatches.Count <= 1) return paragraphMatch.Value;

                    var runs = new System.Collections.Generic.List<CleanRunInfo>();
                    foreach (System.Text.RegularExpressions.Match m in runMatches)
                    {
                        string rawXml = m.Value;

                        // Kiểm tra xem run có chứa text thuần túy không (không chứa tab, br, fldChar, v.v.)
                        bool isTextRun = rawXml.Contains("<w:t") &&
                                         !rawXml.Contains("<w:tab") &&
                                         !rawXml.Contains("<w:br") &&
                                         !rawXml.Contains("<w:fldChar");

                        string text = "";
                        if (isTextRun)
                        {
                            var tMatches = System.Text.RegularExpressions.Regex.Matches(
                                rawXml, @"<w:t(?:\s[^>]*)?>([^<]*)</w:t>", System.Text.RegularExpressions.RegexOptions.Singleline);

                            var tList = new System.Collections.Generic.List<string>();
                            foreach (System.Text.RegularExpressions.Match tm in tMatches)
                            {
                                tList.Add(tm.Groups[1].Value);
                            }
                            string combinedRaw = string.Concat(tList);
                            text = combinedRaw
                                .Replace("&lt;", "<").Replace("&gt;", ">")
                                .Replace("&amp;", "&").Replace("&quot;", "\"").Replace("&apos;", "'");
                        }

                        runs.Add(new CleanRunInfo { RawXml = rawXml, Text = text, IsTextRun = isTextRun, MatchIndex = m.Index, MatchLength = m.Length });
                    }

                    var segmentsToReplace = new System.Collections.Generic.List<CleanReplaceSegment>();
                    int i = 0;
                    while (i < runs.Count)
                    {
                        if (!runs[i].IsTextRun)
                        {
                            i++;
                            continue;
                        }

                        int start = i;
                        while (i < runs.Count && runs[i].IsTextRun)
                        {
                            i++;
                        }
                        int end = i; // exclusive

                        if (end - start > 1)
                        {
                            var subRuns = runs.GetRange(start, end - start);
                            string combinedText = string.Concat(subRuns.Select(r => r.Text));

                            bool hasPlaceholder = false;
                            foreach (var key in replacements.Keys)
                            {
                                if (combinedText.Contains("\u00AB" + key + "\u00BB") ||
                                    combinedText.Contains("<<" + key + ">>") ||
                                    combinedText.Contains("{" + key + "}") ||
                                    combinedText.Contains("[" + key + "]"))
                                {
                                    hasPlaceholder = true;
                                    break;
                                }
                            }

                            if (hasPlaceholder)
                            {
                                string escapedCombined = System.Security.SecurityElement.Escape(combinedText);
                                string firstRunXml = subRuns[0].RawXml;

                                // Chỉ thay thế thẻ <w:t> đầu tiên của run đầu tiên để tránh trùng lặp
                                var tRegex = new System.Text.RegularExpressions.Regex(@"<w:t(?:\s[^>]*)?>.*?</w:t>", System.Text.RegularExpressions.RegexOptions.Singleline);
                                string newRunXml = tRegex.Replace(firstRunXml, "<w:t xml:space=\"preserve\">" + escapedCombined + "</w:t>", 1);

                                // Loại bỏ các thẻ <w:t> thừa nếu có trong firstRunXml
                                int firstTIndex = newRunXml.IndexOf("<w:t xml:space=\"preserve\">");
                                if (firstTIndex >= 0)
                                {
                                    int nextTIndex = newRunXml.IndexOf("<w:t", firstTIndex + 26);
                                    if (nextTIndex >= 0)
                                    {
                                        newRunXml = newRunXml.Substring(0, nextTIndex);
                                        if (!newRunXml.EndsWith("</w:r>")) newRunXml += "</w:r>";
                                    }
                                }

                                segmentsToReplace.Add(new CleanReplaceSegment
                                {
                                    StartIndex = subRuns[0].MatchIndex,
                                    EndIndex = subRuns[subRuns.Count - 1].MatchIndex + subRuns[subRuns.Count - 1].MatchLength,
                                    Replacement = newRunXml
                                });
                            }
                        }
                    }

                    string newBody = pBody;
                    for (int j = segmentsToReplace.Count - 1; j >= 0; j--)
                    {
                        var seg = segmentsToReplace[j];
                        newBody = newBody.Remove(seg.StartIndex, seg.EndIndex - seg.StartIndex)
                                         .Insert(seg.StartIndex, seg.Replacement);
                    }

                    return pStart + newBody + pEnd;
                },
                System.Text.RegularExpressions.RegexOptions.Singleline
            );
        }



        /// <summary>
        /// Thay thế placeholder trực tiếp trong XML, giữ nguyên cấu trúc (tabs, line breaks, run properties).
        /// Tên người ký («nguoiky») và tên nhân viên («name») được in đậm (bold) tự động.
        /// </summary>
        public string ReplacePlaceholdersWithBold(string xmlContent, Dictionary<string, string> replacements)
        {
            // Các key cần in đậm bao gồm cả tên nhân viên, tên người ký và chức vụ người ký
            var boldKeys = new System.Collections.Generic.HashSet<string>(System.StringComparer.Ordinal)
            {
                "name", "nguoiky", "vitri", "SignerName", "SignerPosition"
            };

            return System.Text.RegularExpressions.Regex.Replace(
                xmlContent,
                @"(<w:p(?:\s[^>]*)?>)(.*?)(</w:p>)",
                paragraphMatch =>
                {
                    string pStart = paragraphMatch.Groups[1].Value;
                    string pBody = paragraphMatch.Groups[2].Value;
                    string pEnd = paragraphMatch.Groups[3].Value;

                    // Lấy tất cả các run trong paragraph
                    var runMatches = System.Text.RegularExpressions.Regex.Matches(
                        pBody, @"<w:r(?:\s[^>]*)?>.*?</w:r>", System.Text.RegularExpressions.RegexOptions.Singleline);

                    if (runMatches.Count == 0) return paragraphMatch.Value;

                    string newBody = pBody;
                    // Duyệt ngược từ cuối paragraph lên đầu để khi thay thế không làm lệch index
                    for (int i = runMatches.Count - 1; i >= 0; i--)
                    {
                        var m = runMatches[i];
                        string runXml = m.Value;

                        bool runModified = false;
                        string currentRunXml = runXml;

                        bool foundAny;
                        do
                        {
                            foundAny = false;
                            string matchedKey = null;
                            string matchedPlaceholderPattern = null;

                            foreach (var key in replacements.Keys)
                            {
                                string[] patterns = new string[] {
                                    "\u00AB" + key + "\u00BB",
                                    "&lt;&lt;" + key + "&gt;&gt;",
                                    "<<" + key + ">>",
                                    "{" + key + "}",
                                    "[" + key + "]"
                                };

                                foreach (var p in patterns)
                                {
                                    if (currentRunXml.Contains(p))
                                    {
                                        foundAny = true;
                                        matchedKey = key;
                                        matchedPlaceholderPattern = p;
                                        break;
                                    }
                                }
                                if (foundAny) break;
                            }

                            if (foundAny)
                            {
                                string rawVal = replacements[matchedKey] ?? "";
                                string plainEncoded = System.Security.SecurityElement.Escape(rawVal);
                                bool isBold = boldKeys.Contains(matchedKey) && !string.IsNullOrEmpty(rawVal);

                                // Lấy thuộc tính w:rPr của run hiện tại
                                var rPrMatch = System.Text.RegularExpressions.Regex.Match(currentRunXml, @"<w:rPr(?:\s[^>]*)?>.*?</w:rPr>", System.Text.RegularExpressions.RegexOptions.Singleline);
                                string originalRPr = rPrMatch.Success ? rPrMatch.Value : "";

                                string replacementXml;
                                if (isBold)
                                {
                                    // Tạo rPr mới có in đậm dựa trên rPr gốc
                                    string boldRPr = originalRPr;
                                    if (string.IsNullOrEmpty(boldRPr))
                                    {
                                        boldRPr = "<w:rPr><w:b/><w:bCs/></w:rPr>";
                                    }
                                    else
                                    {
                                        if (!boldRPr.Contains("<w:b/>") && !boldRPr.Contains("<w:b "))
                                        {
                                            int closingBracket = boldRPr.IndexOf(">");
                                            boldRPr = boldRPr.Insert(closingBracket + 1, "<w:b/><w:bCs/>");
                                        }
                                    }

                                    // Tách run
                                    replacementXml = "</w:t></w:r>" +
                                                     "<w:r>" + boldRPr + "<w:t xml:space=\"preserve\">" + plainEncoded + "</w:t></w:r>" +
                                                     "<w:r>" + originalRPr + "<w:t xml:space=\"preserve\">";
                                }
                                else
                                {
                                    // Các trường thường không cần in đậm: Thay thế trực tiếp văn bản trong w:t, giữ nguyên Run
                                    replacementXml = plainEncoded;
                                }

                                currentRunXml = currentRunXml.Replace(matchedPlaceholderPattern, replacementXml);
                                runModified = true;
                            }
                        } while (foundAny);

                        if (runModified)
                        {
                            newBody = newBody.Remove(m.Index, m.Length).Insert(m.Index, currentRunXml);
                        }
                    }

                    return pStart + newBody + pEnd;
                },
                System.Text.RegularExpressions.RegexOptions.Singleline
            );
        }

        public List<Personal4> NOTCreate()
        {
            var temp = db.HDLDs.AsNoTracking().Select(a => a.IDPer);
            var query = from b in db.Personals.AsNoTracking()
                        where !temp.Contains(b.ID) && b.Status == true
                        select new Personal4
                        {
                            ID = b.ID,
                            EndTryDate = b.EndTryDate,
                            Name = b.Name,
                            Position = b.Position,
                            StartDate = b.StartDate,
                            Warning = b.Warning,
                        };

            return query.ToList();
        }

        public List<Personal5> List1()
        {
            var query = from a in db.Personals.AsNoTracking()
                        join b in db.HDLDs.AsNoTracking() on a.ID equals b.IDPer
                        where a.Status == true
                        select new Personal5
                        {
                            ID = a.ID,
                            EndHDLDDate = b.EndDate,
                            Name = a.Name,
                            Position = a.Position,
                            Warning = a.Warning,
                        };

            return query.ToList();
        }

        public List<Personal5> ExpiredSoon(int songayganden)
        {
            DateTime limitDate = DateTime.Today.AddDays(songayganden);
            var query = from a in db.Personals.AsNoTracking()
                        join b in db.HDLDs.AsNoTracking() on a.ID equals b.IDPer
                        where a.Status == true && b.EndDate != null && b.EndDate < limitDate
                        select new Personal5
                        {
                            ID = a.ID,
                            EndHDLDDate = b.EndDate,
                            Name = a.Name,
                            Position = a.Position,
                            Warning = a.Warning,
                        };

            return query.ToList();
        }

        /// <summary>
        /// Lấy danh sách nhân viên chưa ký hợp đồng (ký mới sau thử việc)
        /// Tối ưu hóa Big Data: dùng AsNoTracking, chỉ lấy các cột cần thiết và lọc phía Server
        /// </summary>
        public List<Personal4> GetNotYetSigned(string prefix = null)
        {
            var signedUserIds = db.HDLDs.AsNoTracking().Select(a => a.IDPer);
            var query = db.Personals.AsNoTracking().Where(b => b.Status == true && !signedUserIds.Contains(b.ID));

            if (!string.IsNullOrEmpty(prefix))
            {
                query = query.Where(b => b.ID.StartsWith(prefix));
            }

            var model = query.Select(b => new Personal4
            {
                ID = b.ID,
                EndTryDate = b.EndTryDate,
                Name = b.Name,
                Position = b.Position,
                StartDate = b.StartDate,
                Warning = b.Warning,
            });

            return model.OrderBy(x => x.EndTryDate).ToList();
        }

        /// <summary>
        /// Lấy danh sách nhân viên có hợp đồng sắp hết hạn (tái ký) trong vòng 1 tháng
        /// Tối ưu hóa Big Data: group by để lấy hợp đồng mới nhất, dùng AsNoTracking, lọc phía Server
        /// </summary>
        public List<Personal5> GetExpiringSoon(string prefix = null)
        {
            var limitDate = DateTime.Now.AddMonths(1);

            // Lấy ngày kết thúc hợp đồng mới nhất của từng nhân viên
            var latestContracts = db.HDLDs
                .AsNoTracking()
                .GroupBy(h => h.IDPer)
                .Select(g => new
                {
                    IDPer = g.Key,
                    LatestEndDate = g.Max(h => h.EndDate)
                });

            // Lọc ra nhân viên đang hoạt động có hợp đồng đã hoặc sắp hết hạn
            var query = from p in db.Personals.AsNoTracking()
                        join c in latestContracts on p.ID equals c.IDPer
                        where p.Status == true && c.LatestEndDate != null && c.LatestEndDate <= limitDate
                        select new Personal5
                        {
                            ID = p.ID,
                            EndHDLDDate = c.LatestEndDate,
                            Name = p.Name,
                            Position = p.Position,
                            Warning = p.Warning
                        };

            if (!string.IsNullOrEmpty(prefix))
            {
                query = query.Where(p => p.ID.StartsWith(prefix));
            }

            return query.OrderBy(x => x.EndHDLDDate).ToList();
        }

        /// <summary>
        /// API lấy ngày bắt đầu & ngày kết thúc hợp đồng tự động dựa trên nhân viên và lần ký
        /// </summary>
        public ContractDatesInfo GetContractDatesInfo(string employeeId, int typeH, int? signTime)
        {
            var info = new ContractDatesInfo();
            info.StartDate = DateTime.Today;
            info.EndDate = DateTime.Today.AddDays(364);
            // Các loại HĐ học việc (1) và thực tập sinh (5) thì tự nhập ngày
            info.IsManualInput = (typeH == 1 || typeH == 5);

            var personal = db.Personals.AsNoTracking().FirstOrDefault(x => x.ID == employeeId);
            if (personal == null) return info;

            // Nếu là HĐ học việc hoặc thực tập sinh, không cần tính toán quy luật 3 lần ký
            if (info.IsManualInput)
            {
                info.StartDateStr = info.StartDate.ToString("MM/dd/yyyy");
                info.EndDateStr = info.EndDate.HasValue ? info.EndDate.Value.ToString("MM/dd/yyyy") : "";
                return info;
            }

            // Lọc tất cả hợp đồng đã lập của nhân viên này (loại trừ học việc, thử việc và thực tập sinh khi tính HĐLĐ lần 1, 2, 3)
            var signedContracts = db.HDLDs.AsNoTracking()
                .Where(x => x.IDPer == employeeId && x.TypeH != 1 && x.TypeH != 2 && x.TypeH != 5)
                .OrderBy(x => x.StartDate)
                .ToList();

            // Nếu người dùng chọn rõ SignTime từ view hoặc tính toán tự động dựa trên lần ký truyền vào
            int currentRound = signTime ?? (signedContracts.Count + 1);

            if (currentRound == 1)
            {
                // Lần 1: Bắt đầu = Hết thử việc, Kết thúc = Bắt đầu + 364 ngày
                if (personal.EndTryDate.HasValue)
                {
                    info.StartDate = personal.EndTryDate.Value;
                }
                else if (personal.StartDate.HasValue)
                {
                    info.StartDate = personal.StartDate.Value;
                }
                info.EndDate = info.StartDate.AddDays(364);
            }
            else if (currentRound == 2)
            {
                // Lần 2: Bắt đầu = Kết thúc Lần 1, Kết thúc = Bắt đầu + 364 ngày
                var contract1 = signedContracts.FirstOrDefault(x => x.SignTime == 1) 
                                ?? signedContracts.OrderBy(x => x.StartDate).FirstOrDefault();
                if (contract1 != null && contract1.EndDate.HasValue)
                {
                    info.StartDate = contract1.EndDate.Value.AddDays(1);
                }
                info.EndDate = info.StartDate.AddDays(364);
            }
            else
            {
                // Lần 3 (Vô thời hạn): Bắt đầu = Kết thúc Lần 2, Kết thúc = Không xác định
                var contract2 = signedContracts.FirstOrDefault(x => x.SignTime == 2)
                                ?? (signedContracts.Count > 1 ? signedContracts[1] : signedContracts.LastOrDefault());
                if (contract2 != null && contract2.EndDate.HasValue)
                {
                    info.StartDate = contract2.EndDate.Value.AddDays(1);
                }
                info.EndDate = null; // Vô thời hạn
            }

            info.StartDateStr = info.StartDate.ToString("MM/dd/yyyy");
            info.EndDateStr = info.EndDate.HasValue ? info.EndDate.Value.ToString("MM/dd/yyyy") : "";

            return info;
        }

        /// <summary>
        /// Cập nhật trạng thái đã ký (Signed) của hợp đồng thông qua AJAX
        /// </summary>
        public bool UpdateSignedStatus(string contractId, bool signed)
        {
            try
            {
                var contract = db.HDLDs.Find(contractId);
                if (contract != null)
                {
                    contract.Signed = signed;
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Truy vấn và phân trang danh sách theo dõi ký hợp đồng tối ưu (Big Data)
        /// </summary>
        public IPagedList<TrackingSigningView> GetSigningTrackingPaged(int tabIndex, string searchString, int page, int pageSize)
        {
            // Tối ưu đọc với AsNoTracking
            var activeEmployees = db.Personals.AsNoTracking().Where(p => p.Status == true);

            if (!string.IsNullOrEmpty(searchString))
            {
                activeEmployees = activeEmployees.Where(p => p.ID.Contains(searchString) || p.Name.Contains(searchString));
            }

            // Lấy tất cả hợp đồng của nhân viên đang làm việc để xử lý mapping
            var contracts = db.HDLDs.AsNoTracking()
                .Where(h => h.SignTime == 1 || h.SignTime == 2 || h.SignTime == 3)
                .ToList();

            var departments = db.PersonalGroups.AsNoTracking().ToDictionary(x => x.ID, x => x.Name);
            var positions = db.Positions.AsNoTracking().ToDictionary(x => x.ID, x => x.Name);

            // Dự phóng dữ liệu phía Server (Projection)
            var fullList = activeEmployees.Select(p => new
            {
                p.ID,
                p.Name,
                p.GroupID,
                p.IDPosition,
                p.StartDate
            }).ToList().Select(p => {
                var empContracts = contracts.Where(h => h.IDPer == p.ID).ToList();
                var c1 = empContracts.FirstOrDefault(h => h.SignTime == 1);
                var c2 = empContracts.FirstOrDefault(h => h.SignTime == 2);
                var c3 = empContracts.FirstOrDefault(h => h.SignTime == 3);

                string deptName = "";
                departments.TryGetValue(p.GroupID, out deptName);

                string posName = "";
                positions.TryGetValue(p.IDPosition, out posName);

                return new TrackingSigningView
                {
                    EmployeeId = p.ID,
                    EmployeeName = p.Name,
                    DepartmentName = deptName,
                    PositionName = posName,
                    StartDate = p.StartDate,
                    ContractId1 = c1 != null ? c1.ID : null,
                    Signed1 = c1 != null ? (bool?)c1.Signed : null,
                    ContractId2 = c2 != null ? c2.ID : null,
                    Signed2 = c2 != null ? (bool?)c2.Signed : null,
                    ContractId3 = c3 != null ? c3.ID : null,
                    Signed3 = c3 != null ? (bool?)c3.Signed : null
                };
            }).AsQueryable();

            // Lọc danh sách theo từng Tab
            // tabIndex: 1 -> Chưa ký lần 1, 2 -> Chưa ký lần 2, 3 -> Chưa ký lần 3, 0 -> Tất cả
            if (tabIndex == 1)
            {
                fullList = fullList.Where(x => x.Signed1 == null || x.Signed1 == false);
            }
            else if (tabIndex == 2)
            {
                fullList = fullList.Where(x => x.Signed1 == true && (x.Signed2 == null || x.Signed2 == false));
            }
            else if (tabIndex == 3)
            {
                fullList = fullList.Where(x => x.Signed2 == true && (x.Signed3 == null || x.Signed3 == false));
            }

            return fullList.OrderBy(x => x.EmployeeId).ToPagedList(page, pageSize);
        }
    }
}
