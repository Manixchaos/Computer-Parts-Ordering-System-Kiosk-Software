using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Beta_Version
{
    public partial class Form1 : Form
    {

        private Dictionary<CheckBox, (double price, string description)> checkboxPrices;
        public DateTime TodayDate { get; private set; }
        public Form1()
        {
            InitializeComponent();
            gcash.Visible = false;
            maya.Visible = false;
            TodayDate = DateTime.Today;
            checkboxPrices = new Dictionary<CheckBox, (double, string)>();
            checkboxPrices.Add(checkBox2, (9990, "Windows 10 Pro 64 bit"));
            checkboxPrices.Add(checkBox1, ((4480, "Windows 10 Pro 32 bit")));
            checkboxPrices.Add(checkBox3, (11204.94, "Windows 11 Pro 64 bit"));
            checkboxPrices.Add(checkBox4, (1680, "Windows 8.1 Pro 64 bit"));
            checkboxPrices.Add(checkBox5, (799.99, "Windows 8 Pro 32 bit"));
            checkboxPrices.Add(checkBox13, (1995, "WD Blue SA510 2.5-Inch SATA 6GB/S SSD (250GB)"));
            checkboxPrices.Add(checkBox6, (1680, "Windows 7 Pro 64 bit"));
            checkboxPrices.Add(checkBox7, (1590, "Windows 7 Home Premium 64 bit"));
            checkboxPrices.Add(checkBox8, (1070, "Windows 7 Ultimate 64 bit"));
            checkboxPrices.Add(checkBox9, (1480, "Windows 7 Pro 32 bit"));
            checkboxPrices.Add(checkBox10, (1390, "Windows 7 Home Premium 32 bit"));
            checkboxPrices.Add(checkBox11, (910, "Windows 7 Ultimate 32 bit"));
            checkboxPrices.Add(checkBox12, (380, "ARCTIC MX-6 (4 g)"));
            checkboxPrices.Add(checkBox14, (367, "Arctic MX 2 4g and 8g, MX 4 2g and 4g"));
            checkboxPrices.Add(checkBox15, (170, "Deepcool Z5 Silicon Thermal Paste Syringe"));
            checkboxPrices.Add(checkBox16, (105, "Deepcool Z3 Silicon Syringe"));
            checkboxPrices.Add(checkBox17, (355, "Thermal Grizzly Kryonaut High Performance 1g Thermal Paste"));
            checkboxPrices.Add(checkBox18, (216, "Deepcool Z10 Silicon Syringe"));
            checkboxPrices.Add(checkBox19, (260, "BeQuiet DC1 BZ001 3g High Thermal Conductivity Thermal Paste "));
            checkboxPrices.Add(checkBox20, (199, "Deepcool Gamer Storm G15/G40 Thermal Paste"));
            checkboxPrices.Add(checkBox21, (260, "Arctic MX-4 Thermal Paste for CPU and GPU."));
            checkboxPrices.Add(checkBox22, (550, "Thermalright TFX Thermal Paste for CPU GPU."));
            checkboxPrices.Add(checkBox23, (335, "Thermalright TF9 Thermal Paste for CPU and GPU"));
            checkboxPrices.Add(checkBox24, (170, "ID-COOLING TG15 THERMAL PASTE"));
            checkboxPrices.Add(checkBox25, (188, "COXBYTE 2g/4g 17.5W/mk High Performance Thermal Paste"));
            checkboxPrices.Add(checkBox26, (519, "CORSAIR TM30 Performance Thermal Paste"));
            checkboxPrices.Add(checkBox27, (202.71, "12W/M.K GPU CPU Thermal Paste LED IC Amplifier Chipset Heatsink Cooling "));
            checkboxPrices.Add(checkBox28, (700, "MG Chemicals 8617A-10ML PREMIUM THERMAL PASTE, 3 W/M.K"));
            checkboxPrices.Add(checkBox29, (190, "Gamdias XC3 Performance Thermal Compound"));
            checkboxPrices.Add(checkBox30, (707.78, "Series 9 Extreme Performance ThermalCompound Paste, 30G Large Syringe"));
            checkboxPrices.Add(checkBox31, (366.90, "Gelid Solutions GC-EXTREME Thermal Paste 1g"));
            checkboxPrices.Add(checkBox35, (550, "NZXT Thermal Paste 3g"));
            checkboxPrices.Add(checkBox42, (625, "Coolermaster CryoFuze Ultra-High Performance Thermal Paste 0.7ml"));
            checkboxPrices.Add(checkBox32, (2195, "Seagate Barracuda 120 250Gb 2.5 Sata Solid State Drive"));
            checkboxPrices.Add(checkBox33, (3995, "Kingston Solid State Drive 120GB "));
            checkboxPrices.Add(checkBox34, (3850, "Sandisk SSD Plus SATA III 2.5\" Internal 1TB "));
            checkboxPrices.Add(checkBox36, (2150, "Adata SU650 512GB 2.5-Inch SATA 6GB/S SSD"));
            checkboxPrices.Add(checkBox37, (5295, "Samsung 870 EVO 1TB Sata III 2.5” SSD"));
            checkboxPrices.Add(checkBox38, (2395, "HP S750 512GB SATA 3 3D NAND 2.5-Inch Internal SSD"));
            checkboxPrices.Add(checkBox39, (4950, "Kingston KC600 SATA 3 2.5 NAND 1TB SSD"));
            checkboxPrices.Add(checkBox40, (4195, "HP S750 1TB SATA 3 3D NAND 2.5-Inch Internal SSD"));
            checkboxPrices.Add(checkBox41, (5595, "Samsung 870 QVO 1TB Sata III 2.5” SSD"));
            checkboxPrices.Add(checkBox43, (3750, "Gigabyte Gen3 2500E 1TB PCIE 3.0 X4 NVME SSD"));
            checkboxPrices.Add(checkBox44, (1995, "Micron 2400 1TB NVME M.2 2230 SSD"));
            checkboxPrices.Add(checkBox45, (3150, "Samsung 980 500GB PCIE 3.0 NVME M.2 SSD"));
            checkboxPrices.Add(checkBox46, (5400, "Samsung 980 1TB PCIE 3.0 NVME M.2 SSD"));
            checkboxPrices.Add(checkBox47, (2595, "MSI SPATIUM M390 500GB NVME M.2 SSD"));
            checkboxPrices.Add(checkBox48, (5050, "Corsair MP600 Core XT 1TB GEN4 PCIE X4 NVME M.2 SSD"));
            checkboxPrices.Add(checkBox49, (8495, "Gigabyte Aorus GEN4 7300 PCIE 4.0 4X4 NVME 1.4 2TB SSD With Heatsink"));
            checkboxPrices.Add(checkBox50, (1695, "Kingston NV2 PCIE 4.0 NVME M.2 250GB SSD"));
            checkboxPrices.Add(checkBox51, (4250, "Samsung 980 Pro 500GB PCIE 4.0 NVME M.2 SSD"));
            checkboxPrices.Add(checkBox52, (14995, "Seagate Firecuda 530 NVME PCIE GEN4 X4 M.2 2TB SSD"));
            checkboxPrices.Add(checkBox53, (3395, "WD Blue 2TB PC Hard Drive"));
            checkboxPrices.Add(checkBox54, (3050, "Seagate Harddisk drive 1TB Internal HDD"));
            checkboxPrices.Add(checkBox55, (3995, "Seagate 2TB SkyHawk 256 Memory Speed 7200 RPM Harddisk Drive"));
            checkboxPrices.Add(checkBox56, (5995, "Seagate Barracuda 4TB 3.5, 5400 RPM, Plug and Play Hard Disk Drive"));
            checkboxPrices.Add(checkBox57, (15195, "Western Digital 10tb Harddisk Drive Purple"));
            checkboxPrices.Add(checkBox58, (11250, "Western Digital 8tb Surveillance Harddisk Drive Purple"));
            checkboxPrices.Add(checkBox59, (5040, "Western Digital UltraStar DC HA210 1TB SATA 3.5 HDD"));
            checkboxPrices.Add(checkBox60, (795, "Seagate Harddisk Drive 320gb"));
            checkboxPrices.Add(checkBox61, (1945, "Toshiba 500gb Harddisk Drive"));
            checkboxPrices.Add(checkBox62, (5020, "Western Digital 1tb Harddisk Drive Black"));
            checkboxPrices.Add(checkBox63, (107995, "Lenovo Legion T5 Gaming Desktop PC (Black) "));
            checkboxPrices.Add(checkBox64, (149995, "Ultra C700 Desktop Gaming PC "));
            checkboxPrices.Add(checkBox65, (44995, "SIGMA GT301 GAMING PC "));
            checkboxPrices.Add(checkBox66, (62295, "Aurora Macube 110 White Desktop Gaming PC "));
            checkboxPrices.Add(checkBox67, (99995, "Optima Flow Gaming PC "));
            checkboxPrices.Add(checkBox68, (29995, "ALPHA NX291 Gaming PC"));
            checkboxPrices.Add(checkBox69, (63495, "Aurora C285MP Desktop Gaming PC "));
            checkboxPrices.Add(checkBox70, (45995, "SIGMA SIROCON III Gaming PC"));
            checkboxPrices.Add(checkBox71, (81595, "Sophos Fractal Design North Desktop Gaming PC "));
            checkboxPrices.Add(checkBox72, (99995, "Asus ROG Gaming Desktop (Star Black)"));
            checkboxPrices.Add(checkBox73, (530, "InPlay Wind 05 and Wind 01 Acrylic Side Panel Micro ATX Durable Tempered Glass PC Case"));
            checkboxPrices.Add(checkBox74, (1495, "Fantech Pulse CG71 RGB Mid Tower Case Black"));
            checkboxPrices.Add(checkBox75, (2495, "Fantech Aero CG80 with 4 RGB Fan Mid Tower Case Black"));
            checkboxPrices.Add(checkBox76, (1110, "YGT V300 MAtx Tempered Glass Gaming PC Case White"));
            checkboxPrices.Add(checkBox77, (950, "Neutron 165-5 and 165-2 Honeycomb Micro ATX PC Case with 700W Power Supply"));
            checkboxPrices.Add(checkBox78, (4750, "WJ Coolman Game KM Y60 ATX PC CASE White"));
            checkboxPrices.Add(checkBox79, (670, "Keytech K6 With Power Supply Micro ATX Gaming PC Case Black"));
            checkboxPrices.Add(checkBox80, (950, "InPlay Meteor 03 Mid Tower Black and White Tempered Glass Gaming Case"));
            checkboxPrices.Add(checkBox81, (695, "Keytech T-100 Tempered Glass Micro ATX Gaming PC Case White"));
            checkboxPrices.Add(checkBox82, (2245, "Rakk Marug Micro-ATX Motherboard Black Gaming Case "));
            checkboxPrices.Add(checkBox83, (16302, "Asus ROG Strix Helios Mid Tower Casing RGB"));
            checkboxPrices.Add(checkBox84, (616, "Aerocool P7-C1 Pro Mid Tower PC Case RGB Black"));
            checkboxPrices.Add(checkBox85, (4195, "MSI B450M Pro VDH Max Socket Am4 Ddr4 Motherboard"));
            checkboxPrices.Add(checkBox86, (5790, "Msi Pro H610M-C DDR4 LGA 1700 Motherboard"));
            checkboxPrices.Add(checkBox87, (8750, "MSI MPG Z690 Force WiFi LGA 1700 Motherboard"));
            checkboxPrices.Add(checkBox88, (4050, "Gigabyte A520M DS3H V2 Motherboard"));
            checkboxPrices.Add(checkBox89, (7000, "Gigabyte B760M DS3H Socket LGA 1700 Motherboard"));
            checkboxPrices.Add(checkBox90, (14400, "MSI B650M Tomahawk WiFi AMD Motherboard"));
            checkboxPrices.Add(checkBox91, (7399, "Asus Prime B550M-A WiFi II Socket Am4 D4 Gaming Motherboard"));
            checkboxPrices.Add(checkBox92, (3450, "MSI B450M-A Pro Max II Socket Am4 D4 Motherboard"));
            checkboxPrices.Add(checkBox93, (2850, "Asrock AB350 Pro4+ Socket Am4 Motherboard"));
            checkboxPrices.Add(checkBox94, (2380, "MSI A68HM E33 V2 Motherboard Socket Fm2"));
            checkboxPrices.Add(checkBox95, (12000, "MSI MAG B660 Tomahawk EVA + Project WiFi Socket LGA 1700 D4 Motherboard"));
            checkboxPrices.Add(checkBox96, (3500, "Intel Core i5-3470 3.2GHz Quad-Core DDR3 CPU"));
            checkboxPrices.Add(checkBox97, (4200, "AMD FX-8350 4.0GHz 8-Core DDR3 CPU"));
            checkboxPrices.Add(checkBox98, (12500, "Intel Core i9-12900K 3.2GHz 16-Core DDR5 CPU"));
            checkboxPrices.Add(checkBox99, (8900, "AMD Ryzen 9 5900X 3.7GHz 12-Core DDR4 CPU"));
            checkboxPrices.Add(checkBox100, (7200, "Intel Core i7-12700K 3.6GHz 12-Core DDR5 CPU"));
            checkboxPrices.Add(checkBox101, (6500, "AMD Ryzen 7 5800X 3.8GHz 8-Core DDR4 CPU"));
            checkboxPrices.Add(checkBox102, (5800, "Intel Core i5-12600K 3.7GHz 10-Core DDR5 CPU"));
            checkboxPrices.Add(checkBox103, (4900, "AMD Ryzen 5 5600X 3.7GHz 6-Core DDR4 CPU"));
            checkboxPrices.Add(checkBox104, (3600, "Intel Core i3-12100F 3.3GHz 4-Core DDR4 CPU"));
            checkboxPrices.Add(checkBox105, (2900, "AMD Ryzen 3 3300X 3.8GHz 4-Core DDR4 CPU"));
            checkboxPrices.Add(checkBox106, (11000, "Intel Core i9-13900K 3.0GHz 24-Core DDR5 CPU"));
            checkboxPrices.Add(checkBox107, (9500, "AMD Ryzen 9 7950X 4.5GHz 16-Core DDR5 CPU"));
            checkboxPrices.Add(checkBox108, (8400, "Intel Core i7-13700K 3.4GHz 16-Core DDR5 CPU"));
            checkboxPrices.Add(checkBox109, (7800, "AMD Ryzen 7 7800X3D 4.7GHz 8-Core DDR5 CPU"));
            checkboxPrices.Add(checkBox110, (6200, "Intel Core i5-13600K 3.5GHz 14-Core DDR5 CPU"));
            checkboxPrices.Add(checkBox111, (1200, "Corsair Vengeance 8GB (2x4GB) DDR3 1600MHz RAM"));
            checkboxPrices.Add(checkBox112, (1500, "G.Skill Ripjaws X 16GB (2x8GB) DDR3 2133MHz RAM"));
            checkboxPrices.Add(checkBox113, (3800, "Crucial Ballistix 16GB (2x8GB) DDR4 3200MHz RAM"));
            checkboxPrices.Add(checkBox114, (4500, "G.Skill Trident Z RGB 32GB (2x16GB) DDR4 3600MHz RAM"));
            checkboxPrices.Add(checkBox115, (6200, "Corsair Dominator Platinum RGB 32GB (2x16GB) DDR4 3600MHz RAM"));
            checkboxPrices.Add(checkBox116, (7900, "G.Skill Trident Z5 RGB 32GB (2x16GB) DDR5 6000MHz RAM"));
            checkboxPrices.Add(checkBox117, (9500, "Corsair Dominator Platinum RGB 32GB (2x16GB) DDR5 6200MHz RAM"));
            checkboxPrices.Add(checkBox118, (11000, "G.Skill Trident Z5 RGB 64GB (2x32GB) DDR5 6400MHz RAM"));
            checkboxPrices.Add(checkBox119, (13800, "Corsair Dominator Platinum RGB 64GB (2x32GB) DDR5 6600MHz RAM"));
            checkboxPrices.Add(checkBox120, (16500, "G.Skill Trident Z5 RGB 64GB (2x32GB) DDR5 7200MHz RAM"));
            checkboxPrices.Add(checkBox121, (7500, "NVIDIA GeForce GTX 1050 Ti 4GB GDDR5 Graphics Card"));
            checkboxPrices.Add(checkBox122, (10000, "NVIDIA GeForce GTX 1650 4GB GDDR5 Graphics Card"));
            checkboxPrices.Add(checkBox123, (12500, "AMD Radeon RX 570 4GB GDDR5 Graphics Card"));
            checkboxPrices.Add(checkBox124, (15000, "NVIDIA GeForce GTX 1060 6GB GDDR5 Graphics Card"));
            checkboxPrices.Add(checkBox125, (17500, "NVIDIA GeForce GTX 1660 6GB GDDR5 Graphics Card"));
            checkboxPrices.Add(checkBox126, (20000, "AMD Radeon RX 580 8GB GDDR5 Graphics Card"));
            checkboxPrices.Add(checkBox127, (22500, "NVIDIA GeForce GTX 1660 Ti 6GB GDDR6 Graphics Card"));
            checkboxPrices.Add(checkBox128, (25000, "NVIDIA GeForce GTX 1070 8GB GDDR5 Graphics Card"));
            checkboxPrices.Add(checkBox129, (27500, "NVIDIA GeForce RTX 2060 6GB GDDR6 Graphics Card"));
            checkboxPrices.Add(checkBox130, (30000, "AMD Radeon RX 5600 XT 6GB GDDR6 Graphics Card"));
            checkboxPrices.Add(checkBox131, (32500, "NVIDIA GeForce RTX 3060 12GB GDDR6 Graphics Card"));
            checkboxPrices.Add(checkBox132, (35000, "NVIDIA GeForce GTX 1080 Ti 11GB GDDR5X Graphics Card"));
            checkboxPrices.Add(checkBox133, (37500, "NVIDIA GeForce RTX 3070 8GB GDDR6 Graphics Card"));
            checkboxPrices.Add(checkBox134, (40000, "NVIDIA GeForce RTX 2080 8GB GDDR6 Graphics Card"));
            checkboxPrices.Add(checkBox135, (42500, "NVIDIA GeForce RTX 3080 10GB GDDR6X Graphics Card"));
            checkboxPrices.Add(checkBox136, (2500, "Cooler Master Hyper 212 RGB Black Edition CPU Air Cooler"));
            checkboxPrices.Add(checkBox137, (3000, "Noctua NH-D15 chromax.black, Dual-Tower CPU Cooler"));
            checkboxPrices.Add(checkBox138, (3500, "be quiet! Dark Rock Pro 4, BK022, 250W TDP, CPU Cooler"));
            checkboxPrices.Add(checkBox139, (4000, "NZXT Kraken X53 240mm - RL-KRX53-01 - AIO RGB CPU Liquid Cooler"));
            checkboxPrices.Add(checkBox140, (4500, "Corsair H100i RGB PLATINUM AIO Liquid CPU Cooler,240mm,Dual ML120 PRO RGB PWM Fans"));
            checkboxPrices.Add(checkBox141, (5000, "ARCTIC Liquid Freezer II 240 "));
            checkboxPrices.Add(checkBox142, (5500, "DeepCool Castle 360EX RGB AIO CPU Liquid Cooler"));
            checkboxPrices.Add(checkBox143, (6000, "Thermaltake Floe DX RGB 360 TT Premium Edition"));
            checkboxPrices.Add(checkBox144, (6500, "Cooler Master MasterLiquid ML360R ARGB Close-Loop AIO CPU Liquid Cooler"));
            checkboxPrices.Add(checkBox145, (7000, "EVGA CLC 280mm All-In-One RGB LED CPU Liquid Cooler"));
            checkboxPrices.Add(checkBox146, (12000, "AOC 24G2 24 inch Frameless Gaming IPS Monitor"));
            checkboxPrices.Add(checkBox147, (14000, "ASUS VG248QE 24 inch Full HD 1920x1080 144Hz 1ms HDMI Gaming Monitor"));
            checkboxPrices.Add(checkBox148, (16000, "BenQ EL2870U 28 inch 4K Monitor for Gaming"));
            checkboxPrices.Add(checkBox149, (18000, "Dell S-Series 27-Inch Screen Gaming Monitor (S2719DGF)"));
            checkboxPrices.Add(checkBox150, (20000, "LG 27GL83A-B 27 Inch Ultragear QHD NVIDIA G-SYNC Compatible Gaming Monitor"));
            checkboxPrices.Add(checkBox151, (22000, "Samsung 32-Inch UJ59 UHD 4K Gaming Monitor (LU32J590UQNXZA) "));
            checkboxPrices.Add(checkBox152, (24000, "ASUS TUF Gaming VG27AQ 27” Monitor, 1440P WQHD (2560 x 1440)"));
            checkboxPrices.Add(checkBox153, (26000, "Acer Predator XB271HU bmiprz 27 WQHD (2560x1440)"));
            checkboxPrices.Add(checkBox154, (350, "Promate Easykey-4 Ultra-Slim Quiet Key Wired Keyboard (Black)"));
            checkboxPrices.Add(checkBox155, (5690, "Keychron V5 MAX Custom Mechanical Keyboard - Carbon Black"));
            checkboxPrices.Add(checkBox156, (3995, "Royal Kludge RK-S98 Tri-Mode RGB 98 Keys Hot Swappable Mechanical Keyboard Camping"));
            checkboxPrices.Add(checkBox157, (4595, "Akko Sailor Moon Crystal Mechanical Keyboard Gasket Mount (Akko Fairy Switch)"));
            checkboxPrices.Add(checkBox158, (675, "Promate Combo-CM6 Quiet Keys Wired Keyboard And 1200 DPI Mouse (Black)"));
            checkboxPrices.Add(checkBox159, (995, "E-YOOSO Z-87 Yellow Single Light 87 Keys Wired Mechanical Keyboard (Red Switch)"));
            checkboxPrices.Add(checkBox160, (850, "T-Dagger Tanker T-TGK202 RGB Backlighting Gaming Keyboard (Black)"));
            checkboxPrices.Add(checkBox161, (995, "Delux KM36U 61-Keys Wired Mechanical Gaming Keyboard (Clicky Blue Switch)"));
            checkboxPrices.Add(checkBox162, (1150, "Logitech K380 Multi-Device Bluetooth Keyboard (White)"));
            checkboxPrices.Add(checkBox163, (1000, "Logitech M330 Silent Plus Wireless Mouse"));
            checkboxPrices.Add(checkBox164, (1500, "Microsoft Sculpt Ergonomic Mouse"));
            checkboxPrices.Add(checkBox165, (2000, "Anker Ergonomic Optical USB Wired Vertical Mouse 1000/1600 DPI, 5 Buttons CE100"));
            checkboxPrices.Add(checkBox166, (2500, "Razer DeathAdder Elite Gaming Mouse"));
            checkboxPrices.Add(checkBox167, (3000, "Logitech G502 HERO High Performance Wired Gaming Mouse"));
            checkboxPrices.Add(checkBox168, (3500, "SteelSeries Rival 600 Gaming Mouse"));
            checkboxPrices.Add(checkBox169, (4000, "Corsair Nightsword Gaming Mouse, Black"));
            checkboxPrices.Add(checkBox170, (4500, "Razer Basilisk v2 Wired Gaming Mouse"));
            checkboxPrices.Add(checkBox171, (5000, "Logitech G903 LIGHTSPEED Wireless Gaming Mouse W/ Hero 25K Sensor"));
            checkboxPrices.Add(checkBox172, (5500, "BenQ ZOWIE S2 DIVINA Blue Ergonomic Gaming Mouse for Esports (Medium)"));
            checkboxPrices.Add(checkBox173, (6000, "ROCCAT Kone AIMO Gaming Mouse, Black"));
            checkboxPrices.Add(checkBox174, (1800, "Corsair CX430 430W 80+ Bronze Certified PSU (DDR3)"));
            checkboxPrices.Add(checkBox175, (2200, "EVGA 500W 80+ Bronze Certified PSU (DDR3)"));
            checkboxPrices.Add(checkBox176, (3400, "Cooler Master MWE 650W 80+ Bronze Certified PSU (DDR4)"));
            checkboxPrices.Add(checkBox177, (4600, "Corsair RM650x 650W 80+ Gold Certified Fully Modular PSU (DDR4)"));
            checkboxPrices.Add(checkBox178, (5800, "EVGA SuperNOVA 850W 80+ Gold Certified Fully Modular PSU (DDR4)"));
            checkboxPrices.Add(checkBox179, (7200, "Seasonic FOCUS GX-850 850W 80+ Gold Certified Fully Modular PSU (DDR4/DDR5)"));
            checkboxPrices.Add(checkBox180, (8500, "Corsair HX1000 1000W 80+ Platinum Certified Fully Modular PSU (DDR4/DDR5)"));
            checkboxPrices.Add(checkBox181, (9800, "EVGA SuperNOVA 1200W 80+ Platinum Certified Fully Modular PSU (DDR4/DDR5)"));
            checkboxPrices.Add(checkBox182, (11500, "Corsair AX1600i 1600W 80+ Titanium Certified Fully Modular PSU (DDR4/DDR5)"));
            checkboxPrices.Add(checkBox183, (13000, "Seasonic PRIME TX-1600 1600W 80+ Titanium Certified Fully Modular PSU (DDR4/DDR5)"));
            checkboxPrices.Add(checkBox184, (15000, "EVGA SuperNOVA 2000W 80+ Platinum Certified Fully Modular PSU (DDR4/DDR5)"));
        }

        string payment;
        string result;


        private void checkout_Click(object sender, EventArgs e)
        {
            double totalPrice = 0;
            List<string> checkedDescriptions = new List<string>();
 

            foreach (var pair in checkboxPrices)
            {
                if (pair.Key.Checked)
                {
                    totalPrice += pair.Value.price;
                    checkedDescriptions.Add(pair.Value.description);
                    
                }
            }
            if (totalPrice == 0)
            {
                string message = "Choose item/s to purchase first!";
                string title = "REMINDER";
                MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                result = totalPrice.ToString();
                MessageBox.Show("Proceeding to check out!");

                if (radioButton1.Checked)
                {
                    payment = radioButton1.Text;
                }
                else if (radioButton2.Checked)
                {
                    payment = radioButton2.Text;
                }
                else if (radioButton3.Checked)
                {
                    payment = radioButton3.Text;
                }
                else if (radioButton4.Checked)
                {
                    payment = radioButton4.Text;
                }

                Receipt form3 = new Receipt();
                form3.SetData(result, payment, checkedDescriptions);
                form3.Show();
            }
            
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            label1.Parent = pictureBox56;
            label1.BackColor = Color.Transparent;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            gcash.Visible = true;
            maya.Visible = false;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            gcash.Visible = false;
            maya.Visible = false;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            gcash.Visible = false;
            maya.Visible = false;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            maya.Visible = true;
        }
    }
}
