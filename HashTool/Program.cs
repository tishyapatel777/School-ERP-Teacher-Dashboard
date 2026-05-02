using SchoolERP.Net.Utilities;

try {
    string password = "password";
    string encrypted = EncryptionHelper.Encrypt(password);
    Console.WriteLine("ENCRYPTED_HASH:" + encrypted);
} catch (Exception ex) {
    Console.WriteLine("ERROR:" + ex.Message);
}
