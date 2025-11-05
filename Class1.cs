using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tamilbible
{
    class Class1
    {
        public static int mainid = 1;
        public static int queryid = 1;
        public static int tamilorenglish = 1;
        public static int dict_id = 1;
        public static string aarastri = " ";
        public static int aaratemp = 0;
        public static int aarathbibid = 1;
        public static int aarathanid = 1;
        public static int aarathango = 1;
        public static string aarathanstring = " ";
        public static string aarathancc = "";
        public static int searchid;
        public static string myData="";
        public static int id=1;
        public static string song = "";
        public static string searchletter = "";
        public static string searchword = "";
        public static string sword = "";
        public static string name = "";
        public static int tesid = 1;
        public static int bookid = 1;
        public static int bookid2 = 1;
        public static int chapid =1;
        public static int v1 = 1;
        public static int v2 = 1;
        public static int se = 1;
        public static int fz = 16;
        public static int otherfz = 4;
        public static int aara = 20;
        public static string[] Hbo = { "1 Mose", "2 Mose", "3 Mose", "4 Mose", "5 Mose","Josua","Richter","Rut", "1 Samuel", "2 Samuel","1 Konige", "2 Konige", "1 Chronik", "2 Chronil", "Ezra", "Nehemia", "Esther", "Hiob",  "Pslam","Spruche","Prediger","Hohelied","Jesaja","Jeremia","Klagelieder","Hesekiel","Daniel","Hosea","Joel","Amos","Obadja","Jona","Micha","Nahum","Habakuk","Zephanja","Haggai","Sacharja","Maleachi","Matthäus","Markus","Lukas","Johannes","Apostelgeschichte","Römer","1 Korinther","2 Korinther","Galater","Epheser","Philipper","Kolosser","1 Thessalonicher","2 Thessalonicher","1 Timotheus","2 Timotheus","Titus","Philemon","Hebräer","Jakobus","1 Petrus","2 Petrus","1 Johannes","2 Johannes","3 Johannes","Judas","Offenbarung"};
        public static string[] boeng = { "Genesis", "Exodus", "Levitics", "Numbers", "Deuteronomy", "Josuah", "Judges", "Ruth", "1 Samuel", "2 Samuel", "1 Kings", "2 Kings", "1 Chronicles", "2  Chronicles", "Ezra", "Nehemiah", "Esther", "Job", "Psalms", "Proverbs", "Eccelesiastes", "Song of Songs", "Isaish", "Jeremiah", "Lamentation", "Ezekiel", "Daniel", "Hosea", "Joel", "Amos", "Obadiah", "Jonah", "Micah", "Nahum", "Habakkuk", "Zephaniah", "Haggai", "Zechariah", "Malachi", "Matthew", "Mark", "Luke", "John", "Acts", "Romans", "1 Corinthians", "2 Chorinthians", "Galatians", "Ephesians", "Philippians", "Colossians", "1 Thessalonians", "2 Thessalonians", "1 Timothy", "2 Timothy", "Titus", "Philomon", "Hebrews", "James", "1 Peter", "2 Peter", "1 John", "2 John", "3 John", "Jude", "Revelation" };
        public static string[] bo = { "ஆதியாகமம்", "யாத்திராகமம்", "லேவியராகமம்", "எண்ணாகமம்", "உபாகமம்", "யோசுவா", "நியாயதிபதிகள்", "ரூத்", "1 சாமுவேல்", "2 சாமுவேல்", "1 இராஜாக்கள்", "2 இராஜாக்கள்", "1 நாளாகமம்", "2  நாளாகமம்", "எஸ்றா", "நெகேமியா", "எஸ்தர்", "யோபு", "சங்கீதம்", "நீதிமொழிகள்", "பிரசங்கி", "உன்னதப்பாட்டு", "ஏசாயா", "எரேமியா", "புலம்பல்", "எசேக்கியேல்", "தானியேல்", "ஓசியா", "யோவேல்", "ஆமோஸ்", "ஒபதியா", "யோனா", "மீகா", "நாகூம்", "ஆபகூக்", "செப்பனியா", "ஆகாய்", "சகரியா", "மல்கியா", "மத்தேயு", "மாற்கு", "லூக்கா", "யோவான்", "அப்போஸ்தலர்", "ரோமர்", "1 கொரிந்தியர்", "2 கொரிந்தியர்", "கலாத்தியர்", "எபேசியர்", "பிலிப்பியர்", "கொலோசேயர்", "1 தெசலோனிக்கேயர்", "2 தெசலோனிக்கேயர்", "1 தீமோத்தேயு", "2 தீமோத்தேயு", "தீத்து", "பிலமோன்", "எபிரேயர்", "யாக்கோபு", "1 பேதுரு", "2 பேதுரு", "1 யோவான்", "2 யோவான்", "3 யோவான்", "யூதா", "வெளிப்படுத்தின விசேஷம்" };
        public static int[] cid = { 50, 40, 27, 36, 34, 24, 21, 4, 31, 24, 22, 25, 29, 36, 10, 13, 10, 42, 150, 31, 12, 8, 66, 52, 5, 48, 12, 14, 3, 9, 1, 4, 7, 3, 3, 3, 2, 14, 4, 28, 16, 24, 21, 28, 16, 16, 13, 6, 6, 4, 4, 5, 3, 6, 4, 3, 1, 13, 5, 5, 3, 5, 1, 1, 1, 22 };
        public static string[] biblist = { "வேதாகமம்", "வசனம் தேடல்"};
        public static string[] songlist = { "பாடல் வரிசை","பாடல் தேட", "பாடல் எண் செல்ல", "இயற்றியவர்"};        
        public static string[] worshiplist = { "காலை ஆராதனை", "நற்கருணை ஆயத்த ஆராதனை", "நற்கருணை ஆராதனை", "Morning Service","Communion Service","வழிபாட்டு முறைமை 1", "வழிபாட்டு முறைமை 2", "வழிபாட்டு முறைமை 3" , "மூன்றாம் ஆராதனை", "Third Service" };
        public static string[] colorbackid = { "#FFFFFF", "#000000" };
	    public static string[] colortextid = { "#FFFFFF", "#000000"};
		public static string[] colorname = { "White", "Black"};
        public static string[] colorname1 = { "White", "Black"};
        public static string[] colorbackid1 = { "#FFFFFF", "#919191", "#FFD700", "#32CD32", "#B0171F", "#DC143C", "#FF00FF", "#0000FF", "#00BFFF" };
        public static string cbackid1;
        public static string lbackid1 = "#FFFFFF";
        public static string ctextid1;
        public static int authoref;
        public static string[] authorid = {"அண்ணாவியார் யோ","அருமைநாயகம் ச","அருளப்பன் யோ ச","அருளப்பன்.மா.பவுல்","அருளானந்தம் தா","அருளானந்தம் பிரசங்கியார்","அல்வின் ஆ","அழகு சுந்தரம்","ஆபிரகாம் பண்டிதர்","ஆபிரகாம் எபிநேசர்","இஸ்ரவேல் எஸ்","எரேமியா சு ச", "எலியேசர் ஐ த","எமில் ஜெபசிங்","ஏசடியான் ஐயர்","ஏசுதாசன், சவரிராயன், டாக்டர்","ஏசுதாசன் எம் எஸ்","ஐயாத்துரை பாகவதர் த","ஐசக் ஜோதி","கடையனோடி பாக்கியநாதன்","காபிரியேல் உபதேசியார்","கிருஷ்ண பிள்ளை எ ஆ","கிறிஸ்மஸ் சா ஈ", "குளோரியா எ ஜ","சட்டாம் பிள்ளை ஆ நா","சத்தியநாதன் பிள்ளை த","சத்தியவாசகம் பண்டிதர்","சத்தியசாட்சி பொ ஆ","சந்தியாகு வே","சவரிமுத்து உபதேசியார்","சவரிமுத்து அ போதகர்","சவரிராயன் ஏசு","செல்லத்துரை","சாமுவேல் ஞா",
"சாமுவேல் ஜ","சாமுவேல் ஜ ஏ","சாமுவேல் ஜ த","சாமுவேல் ம","சாலமோன் ஒய் எம்","சாராள் நவரோஜி","சிங்க் ச ஜெ","சீமோன் ஐயர் சா","சுந்தரம் வீ பா கா","சுவாமிக்கண்ணு வெ","ஞானமணி ச த", "ஞானமணி ச பே","ஞானமணி யே","ஞானவரம் எம்","ஞானபரணம் பண்டிதர் தே அ","ஜெயராஜ் வீ","ஜேக்கப் ஆர் எஸ்","ஜோதி ஐசக்","டேவிட் சி ஆர் டபிள்யூ","டிக்கிகஸ் எபிநேசர்","டிக்கிகஸ் பக்தன்","தயானந்தன் பிரான்சிஸ் தி", "தனபாண்டியன் த அ","தாவீது பாக்கியநாதன்","தானியேல் ஆ த","தாமஸ் தங்கராஜ் மெ","தியாபிலஸ் அப்பாவு ஜே","தேவசகாயம் உபாத்தியாயர்","தேவசகாயம் மு","தேவசகாயம் வே","தேவசகாயம் எழுத்தர்","தேவசிகாமணி சாஸ்திரியார்","தேவதாசன் அ","தேவவரம்", "தைரியம்","நல்லையா சா ஜா","நாராயன் வாமன் திலகர்","பலவேந்திரம் த","பரமானந்தம் சா","பாக்கியநாதன் ஈ சா","பால்மர் யோ","பாளையங்கோட்டை பாடல்","பிச்சைமுத்து","பிரக்கன்ரிஜ் ர","புஷ்பநாதன் ஜி", "பென்யமீன் வே ஜ","பொன்னுசுவாமி ல","மதுரநாயகம் உபதேசியார்","மரியான் உபதேசியார்","மல்லிகா துரைப்பாண்டியன்","மாசில்லாமணி ஆசிரியர் சா","மாசிலாமணி வே","முத்துசாமி உபாத்தியாயர்","மோகன்ராஜ் ஆர்","மோகன் ராஜ் பீட்டர்","யாக்கோபு யோ", "யோசுவா உபாத்தியாயர்","யோசேப்பு ச","யோசேப்பு த","யோவான் ப ஈ","ரத்ன பரதேசியார்","வில்லியம் ஜி ச","வின்பிரட்","வீரமா முனிவக்","வெப்","வேதக்கண் அ","வேதமாணிக்கம் ம", "வேதநாயகம் ஜி சே","வேதநாயகம்  பாகவதர்","வேதநாயகம் சாஸ்திரியார்","ஸ்தேவான்"};
    }
}
