using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace MsExInvLinkage
{
    internal class EdiFile
    {
            internal enum ediFileTypeOrder
            {
                VS,
                IMC,
                EXC,
                IMB,
                EXB,
                LST,
                ACT,
                DLC,
                UNW
            }

            private string _filePath;
            public EdiFile(string filePath)
            {
                _filePath = filePath;

            }

            internal string FilePath
            {
                get
                {
                    return _filePath;
                }
            }

            internal string FileName
            {
                get
                {
                    return Path.GetFileName(_filePath);
                }
            }

            private string GetFilePart(int part)
            {
                var fileNmNoExt = Path.GetFileNameWithoutExtension(_filePath);
                var parts = fileNmNoExt.Split('_');
                if (parts.Length <= part) return "";
                return parts[part];
            }

            internal string FilePartSendReceive
            {
                get
                {
                    return GetFilePart(0);
                }
            }

            internal string FilePartTerminal
            {
                get
                {
                    return GetFilePart(1);
                }
            }

            internal string FilePartShipper
            {
                get
                {
                    return GetFilePart(2);
                }
            }

            internal string FilePartDataType
            {
                get
                {
                    var tmp = GetFilePart(3);
                    if (tmp.EndsWith("VS"))
                    {
                        return "VS";
                    }
                    return tmp.SubStrR(3);
                }
            }

            internal int FileDataTypeOrder
            {
                get
                {
                    ediFileTypeOrder orderId;

                    switch (FilePartDataType)
                    {
                        case "VS": //本船動静
                            orderId = ediFileTypeOrder.VS;
                            break;
                        case "LST": //積卸情報
                            orderId = ediFileTypeOrder.LST;
                            break;
                        case "IMC": //輸入コンテナ情報
                            orderId = ediFileTypeOrder.IMC;
                            break;
                        case "EXC": //輸出コンテナ情報
                            orderId = ediFileTypeOrder.EXC;
                            break;
                        case "IMB": //輸入ボリューム情報
                            orderId = ediFileTypeOrder.IMB;
                            break;
                        case "EXB": //輸出ボリューム情報
                            orderId = ediFileTypeOrder.EXB;
                            break;
                        case "AC6": //Activity(ゲート実績)
                            orderId = ediFileTypeOrder.ACT;
                            break;
                        case "DL6": //Stowage(本船実績)
                            orderId = ediFileTypeOrder.DLC;
                            break;
                        default:
                            orderId = ediFileTypeOrder.UNW;
                            break;
                    }
                    return (int)orderId;
                }
            }

            internal string FilePartCreateDate
            {
                get
                {
                    return GetFilePart(4);
                }
            }
        }
}
