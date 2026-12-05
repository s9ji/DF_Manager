using System;
using System.Collections.Generic;
using DF_Manager.Models;
using zkemkeeper;

namespace DF_Manager.Services
{
    /// <summary>
    /// خدمة إدارة حسابات مستخدمي جهاز البصمة (إضافة، تعديل، حذف، صلاحيات، وتسجيل بصمات)
    /// </summary>
    public class UserManagementService
    {
        /// <summary>
        /// قراءة كافة المستخدمين وقوالب بصماتهم المسجلة من ذاكرة الجهاز
        /// </summary>
        public List<UserGridModel> GetAllUsers(CZKEMClass zk)
        {
            var list = new List<UserGridModel>();

            try
            {
                zk.EnableDevice(1, false);

                int totalFpCount = 0;
                try
                {
                    zk.GetDeviceStatus(1, 1, ref totalFpCount); // عدد البصمات في الجهاز
                }
                catch { }

                int detectedAlgo = 0;
                try
                {
                    string fpVer = "";
                    if (zk.GetSysOption(1, "~ZKFPVersion", out fpVer) && !string.IsNullOrEmpty(fpVer))
                    {
                        if (fpVer.Trim().StartsWith("10")) detectedAlgo = 10;
                        else if (fpVer.Trim().StartsWith("9")) detectedAlgo = 9;
                    }
                }
                catch { }

                zk.ReadAllUserID(1);
                if (totalFpCount > 0)
                {
                    zk.ReadAllTemplate(1);
                }

                string enrollNum, name, password;
                int privilege;
                bool enabled;

                while (zk.SSR_GetAllUserInfo(1, out enrollNum, out name, out password, out privilege, out enabled))
                {
                    if (string.IsNullOrWhiteSpace(enrollNum)) continue;
                    enrollNum = enrollNum.Trim();

                    string card = "";
                    zk.GetStrCardNumber(out card);

                    int fpCount = 0;
                    if (totalFpCount > 0)
                    {
                        for (int finger = 0; finger < 10; finger++)
                        {
                            string tmpData = "";
                            int tmpLength = 0;
                            int flag = 0;
                            bool gotTmp = false;

                            if (detectedAlgo == 10)
                            {
                                try
                                {
                                    if (zk.GetUserTmpExStr(1, enrollNum, finger, out flag, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                        gotTmp = true;
                                }
                                catch { }
                            }
                            else if (detectedAlgo == 9)
                            {
                                try
                                {
                                    if (zk.SSR_GetUserTmpStr(1, enrollNum, finger, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                        gotTmp = true;
                                }
                                catch { }
                            }
                            else
                            {
                                try
                                {
                                    if (zk.GetUserTmpExStr(1, enrollNum, finger, out flag, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                    {
                                        gotTmp = true;
                                        detectedAlgo = 10;
                                    }
                                }
                                catch { }

                                if (!gotTmp)
                                {
                                    try
                                    {
                                        if (zk.SSR_GetUserTmpStr(1, enrollNum, finger, out tmpData, out tmpLength) && !string.IsNullOrEmpty(tmpData))
                                        {
                                            gotTmp = true;
                                            detectedAlgo = 9;
                                        }
                                    }
                                    catch { }
                                }

                                if (!gotTmp && int.TryParse(enrollNum, out int intEnroll))
                                {
                                    try
                                    {
                                        if (zk.GetUserTmpStr(1, intEnroll, finger, ref tmpData, ref tmpLength) && !string.IsNullOrEmpty(tmpData))
                                        {
                                            gotTmp = true;
                                            detectedAlgo = 1;
                                        }
                                    }
                                    catch { }
                                }
                            }

                            if (gotTmp && !string.IsNullOrEmpty(tmpData))
                            {
                                fpCount++;
                            }
                        }
                    }

                    list.Add(new UserGridModel
                    {
                        EnrollNumber = enrollNum,
                        Name = name?.Trim() ?? "",
                        Privilege = privilege,
                        Password = password?.Trim() ?? "",
                        CardNumber = card?.Trim() ?? "",
                        IsEnabled = enabled,
                        FingerprintCount = fpCount
                    });
                }
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }

            return list;
        }

        /// <summary>
        /// حفظ مستخدم جديد أو تحديث بيانات مستخدم حالي
        /// </summary>
        public bool SaveOrUpdateUser(CZKEMClass zk, string enroll, string name, string pwd, string card, int privilege, bool isEnabled, out string error)
        {
            error = string.Empty;
            try
            {
                zk.EnableDevice(1, false);

                if (!string.IsNullOrEmpty(card))
                {
                    zk.SetStrCardNumber(card);
                }

                bool userSet = zk.SSR_SetUserInfo(1, enroll, name ?? "", pwd ?? "", privilege, isEnabled);

                if (!userSet)
                {
                    int errCode = 0;
                    zk.GetLastError(ref errCode);
                    error = $"فشل حفظ بيانات المستخدم في الجهاز (رمز الخطأ: {errCode})";
                    return false;
                }

                zk.RefreshData(1);
                try { zk.Beep(1); } catch { }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }
        }

        /// <summary>
        /// حذف مستخدم وبصماته من جهاز البصمة
        /// </summary>
        public bool DeleteUser(CZKEMClass zk, string enrollNumber, out string error)
        {
            error = string.Empty;
            try
            {
                zk.EnableDevice(1, false);

                bool ok = zk.SSR_DeleteEnrollData(1, enrollNumber, 12);
                if (ok)
                {
                    zk.RefreshData(1);
                }
                return ok;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }
        }

        /// <summary>
        /// إلغاء صلاحية المشرف وتحويل الحساب إلى مستخدم عادي (فك قفل الجهاز)
        /// </summary>
        public bool ClearAdminPrivilege(CZKEMClass zk, UserGridModel user, out string error)
        {
            error = string.Empty;
            try
            {
                zk.EnableDevice(1, false);

                bool ok = zk.SSR_SetUserInfo(1, user.EnrollNumber, user.Name, user.Password, 0, user.IsEnabled);
                if (ok)
                {
                    zk.RefreshData(1);
                }
                return ok;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
            }
        }

        /// <summary>
        /// بدء عملية تسجيل بصمة إصبع جديدة على حساس الجهاز
        /// </summary>
        public bool StartEnrollFingerprint(CZKEMClass zk, string enrollNumber, int fingerIndex, out string error)
        {
            error = string.Empty;
            try
            {
                zk.EnableDevice(1, true); // فك القفل ليتمكن الموظف من البصم
                return zk.StartEnrollEx(enrollNumber, fingerIndex, 1);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
