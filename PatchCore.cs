using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;
using System.Diagnostics;

public class PatchFile { public string path; public string before; public string after; }
public class GuardFile { public string path; public string sha256; }
public class PatchManifest { public string id; public string version; public string exe; public string backup; public PatchFile[] files; public GuardFile[] guards; }
public class PatchRecord { public string id; public string version; public string manifest; public string phase; }
public static class PatchCore {
 static PatchManifest M; static string manifestHash; static Dictionary<string,byte[]> payload;
 static JavaScriptSerializer Json=new JavaScriptSerializer();
 static string Hash(byte[] bytes) { using(var s=SHA256.Create())return BitConverter.ToString(s.ComputeHash(bytes)).Replace("-","").ToLowerInvariant(); }
 static string HashFile(string p) { using(var f=File.OpenRead(p))using(var s=SHA256.Create())return BitConverter.ToString(s.ComputeHash(f)).Replace("-","").ToLowerInvariant(); }
 static byte[] Resource(string name) { using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)){if(s==null)throw new IOException("설치 데이터가 없습니다.");using(var b=new MemoryStream()){s.CopyTo(b);return b.ToArray();}} }
 static string Safe(string root,string relative) {
  if(String.IsNullOrEmpty(relative)||Path.IsPathRooted(relative)||relative.Contains(":"))throw new IOException("잘못된 패치 경로입니다.");
  string path=Path.GetFullPath(Path.Combine(root,relative.Replace('/',Path.DirectorySeparatorChar)));
  if(!path.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new IOException("잘못된 패치 경로입니다.");
  if(path.Length>210)throw new IOException("설치 경로가 너무 깁니다. 게임을 더 짧은 경로의 Steam 라이브러리로 옮겨 주세요.");
  string p=path;
  while(p!=null&&p.Length>root.Length){
   if((File.Exists(p)||Directory.Exists(p))&&(File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)throw new IOException("연결된 파일 또는 폴더에는 설치할 수 없습니다.");
   p=Path.GetDirectoryName(p);
  }
  return path;
 }
 static bool Match(string p,string expected) { return expected==null?!File.Exists(p):File.Exists(p)&&HashFile(p)==expected; }
 static void Load() {
  byte[] bytes=Resource("PatchManifest");manifestHash=Hash(bytes);M=Json.Deserialize<PatchManifest>(Encoding.UTF8.GetString(bytes));
  payload=new Dictionary<string,byte[]>(StringComparer.OrdinalIgnoreCase);
  using(var stream=new MemoryStream(Resource("PatchPayload")))using(var zip=new ZipArchive(stream,ZipArchiveMode.Read))foreach(var entry in zip.Entries){
   using(var input=entry.Open())using(var output=new MemoryStream()){input.CopyTo(output);payload.Add(entry.FullName,output.ToArray());}
  }
  var paths=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  foreach(var f in M.files)if(!paths.Add(f.path)||!payload.ContainsKey(f.path)||Hash(payload[f.path])!=f.after)throw new IOException("설치 데이터가 손상되었습니다.");
  if(paths.Count!=payload.Count)throw new IOException("설치 파일 목록이 일치하지 않습니다.");
 }
 static string Validate(string root) {
  root=Path.GetFullPath(root.Trim().Trim('"')).TrimEnd('\\');
  if(!Directory.Exists(root))throw new IOException("게임 설치 폴더를 확인해 주세요.");
  foreach(var f in M.files)Safe(root,f.path);
  Safe(root,M.backup+"/original_0.bin");
  foreach(var g in M.guards)if(!Match(Safe(root,g.path),g.sha256))throw new IOException("지원 원본과 다른 파일입니다: "+g.path+"\nSteam 빌드 24063015의 정상 원본이 필요합니다.");
  foreach(var p in Process.GetProcessesByName(Path.GetFileNameWithoutExtension(M.exe))){p.Dispose();throw new IOException("게임을 종료한 뒤 다시 시도해 주세요.");}
  return root;
 }
 static string Backup(string root) { return Safe(root,M.backup); }
 static string Original(string root,int index) { return Path.Combine(Backup(root),"original_"+index+".bin"); }
 static void VerifyBackup(string root) {
  string dir=Backup(root);var record=Json.Deserialize<PatchRecord>(File.ReadAllText(Path.Combine(dir,"record.json"),Encoding.UTF8));
  if(record.id!=M.id||record.version!=M.version||record.manifest!=manifestHash||record.phase!="installed")throw new IOException("지원하지 않거나 중단된 설치 기록입니다. 백업을 보존하고 패치를 확인해 주세요.");
  var allowed=new HashSet<string>(StringComparer.OrdinalIgnoreCase);allowed.Add("record.json");
  for(int n=0;n<M.files.Length;n++)if(M.files[n].before!=null){
   if(!Match(Original(root,n),M.files[n].before))throw new IOException("원본 복구 백업이 없거나 손상되었습니다.");allowed.Add("original_"+n+".bin");
  }
  foreach(string file in Directory.GetFileSystemEntries(dir))if(!allowed.Contains(Path.GetFileName(file)))throw new IOException("백업 폴더에 알 수 없는 파일이 있습니다. 보존 후 확인해 주세요.");
 }
 static void VerifyOutputs(string root,bool patched) { foreach(var f in M.files)if(!Match(Safe(root,f.path),patched?f.after:f.before))throw new IOException("파일 상태가 예상과 다릅니다: "+f.path); }
 static void AtomicBytes(string target,byte[] data) {
  Directory.CreateDirectory(Path.GetDirectoryName(target));string tmp=target+".etashi-"+Guid.NewGuid().ToString("N");
  try { File.WriteAllBytes(tmp,data);if(File.Exists(target))File.Replace(tmp,target,null);else File.Move(tmp,target); }
  finally { if(File.Exists(tmp))File.Delete(tmp); }
 }
 static void CleanupBackup(string root) {
  for(int n=0;n<M.files.Length;n++)if(M.files[n].before!=null)File.Delete(Original(root,n));
  File.Delete(Path.Combine(Backup(root),"record.json"));
  if(Directory.GetFileSystemEntries(Backup(root)).Length==0)Directory.Delete(Backup(root));
 }
 static void EmptyAddedDirectories(string root) {
  foreach(var f in M.files)if(f.before==null){string dir=Path.GetDirectoryName(Safe(root,f.path));if(Directory.Exists(dir)&&Directory.GetFileSystemEntries(dir).Length==0)Directory.Delete(dir);}
 }
 static void Install(string root) {
  if(Directory.Exists(Backup(root))){VerifyBackup(root);VerifyOutputs(root,true);Console.WriteLine("같은 버전이 정상 설치되어 있습니다.");return;}
  VerifyOutputs(root,false); // Also rejects manual patches without authentic backups.
  Directory.CreateDirectory(Backup(root));var changed=new List<int>();
  try {
   for(int n=0;n<M.files.Length;n++)if(M.files[n].before!=null){File.Copy(Safe(root,M.files[n].path),Original(root,n));if(HashFile(Original(root,n))!=M.files[n].before)throw new IOException("원본 백업 검사 실패");}
   var record=new PatchRecord{id=M.id,version=M.version,manifest=manifestHash,phase="prepared"};
   File.WriteAllText(Path.Combine(Backup(root),"record.json"),Json.Serialize(record),new UTF8Encoding(false));
   for(int n=0;n<M.files.Length;n++){AtomicBytes(Safe(root,M.files[n].path),payload[M.files[n].path]);changed.Add(n);}
   VerifyOutputs(root,true);record.phase="installed";AtomicBytes(Path.Combine(Backup(root),"record.json"),Encoding.UTF8.GetBytes(Json.Serialize(record)));
   VerifyBackup(root);Console.WriteLine("한국어 패치 설치 및 파일 검사가 완료되었습니다.");
  } catch(Exception original) {
   try {
    for(int n=changed.Count-1;n>=0;n--){int ix=changed[n];var f=M.files[ix];string target=Safe(root,f.path);if(f.before==null)File.Delete(target);else AtomicBytes(target,File.ReadAllBytes(Original(root,ix)));}
    VerifyOutputs(root,false);CleanupBackup(root);EmptyAddedDirectories(root);
   } catch(Exception rollback){throw new IOException("설치 실패 후 자동 복구도 중단되었습니다. 백업 폴더를 보존해 주세요.\n"+original.Message+"\n"+rollback.Message);}
   throw new IOException("설치하지 못해 변경 내용을 원래대로 되돌렸습니다.\n"+original.Message);
  }
 }
 static void Restore(string root) {
  if(!Directory.Exists(Backup(root)))throw new IOException("자동 설치기의 원본 백업이 없습니다. 수동판은 직접 보관한 원본을 복원해 주세요.");
  VerifyBackup(root);VerifyOutputs(root,true);var changed=new List<int>();
  try {
   for(int n=0;n<M.files.Length;n++){var f=M.files[n];string target=Safe(root,f.path);if(f.before==null)File.Delete(target);else AtomicBytes(target,File.ReadAllBytes(Original(root,n)));changed.Add(n);}
   VerifyOutputs(root,false);
  } catch(Exception original) {
   try {for(int j=changed.Count-1;j>=0;j--){var f=M.files[changed[j]];AtomicBytes(Safe(root,f.path),payload[f.path]);}VerifyOutputs(root,true);}
   catch(Exception rollback){throw new IOException("복구 작업이 중단되었습니다. 원본 백업을 보존해 주세요.\n"+original.Message+"\n"+rollback.Message);}
   throw new IOException("복구하지 못해 설치 상태로 되돌렸습니다.\n"+original.Message);
  }
  CleanupBackup(root);EmptyAddedDirectories(root);Console.WriteLine("원본 복구 및 패치 추가 파일 제거를 완료했습니다.");
 }
 public static int Main(string[] args) {
  try {
   if(args.Length!=2||(args[0]!="/install"&&args[0]!="/restore"))throw new ArgumentException("잘못된 설치 명령입니다.");
   Load();string root=Validate(args[1]);if(args[0]=="/install")Install(root);else Restore(root);return 0;
  }catch(Exception ex){Console.Error.WriteLine(ex.Message);return 1;}
 }
}
