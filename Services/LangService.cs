using System.Globalization;

namespace PlasticBagsFactory.Services;

public class LangService
{
    private static readonly Dictionary<string, (string En, string Ar)> Translations = new(StringComparer.OrdinalIgnoreCase)
    {
        ["AppTitle"] = ("Plastic Bags Factory", "مصنع الأكياس البلاستيكية"),
        ["BagStore"] = ("BagStore", "متجر الأكياس"),
        ["MyOrders"] = ("My Orders", "طلباتي"),
        ["Products"] = ("Products", "المنتجات"),
        ["InventoryPOs"] = ("Inventory & POs", "المخزون والمشتريات"),
        ["ProductionAttendance"] = ("Production & Attendance", "الإنتاج والحضور"),
        ["MyTasks"] = ("My Tasks", "مهامي"),
        ["AccountingSalaries"] = ("Accounting & Salaries", "المحاسبة والرواتب"),
        ["SupplierPortal"] = ("Supplier Portal", "بوابة الموردين"),
        ["Cart"] = ("Cart", "السلة"),
        ["SignIn"] = ("Sign In", "تسجيل الدخول"),
        ["Logout"] = ("Logout", "تسجيل الخروج"),
        ["FactoryWeb"] = ("Factory Web", "بوابة المصنع"),
        ["LoginSubtitle"] = ("Welcome to our factory web, please enter your username and password to login", "مرحبًا بك في نظام المصنع، يرجى إدخال اسم المستخدم وكلمة المرور"),
        ["UserNameEmail"] = ("User Name (Email)", "اسم المستخدم (البريد الإلكتروني)"),
        ["Password"] = ("Password", "كلمة المرور"),
        ["RememberMe"] = ("Remember me", "تذكرني"),
        ["CreateCustomerAccount"] = ("Create a Customer Account", "إنشاء حساب عميل جديد"),
        ["QuickDemoAccounts"] = ("Quick Demo Accounts (Password: Factory@123):", "حسابات تجريبية سريعة (كلمة المرور: Factory@123):"),
        ["RegisterTitle"] = ("Create Customer Account", "إنشاء حساب عميل"),
        ["RegisterSubtitle"] = ("Register to browse products, place custom roll orders, and track deliveries.", "سجل لتصفح المنتجات وطلب الرولات ومتابعة التوصيل."),
        ["FullName"] = ("Full Name", "الاسم الكامل"),
        ["Email"] = ("Email", "البريد الإلكتروني"),
        ["PhoneNumber"] = ("Phone Number", "رقم الهاتف"),
        ["DeliveryAddress"] = ("Delivery Address", "عنوان التوصيل"),
        ["CreateAccount"] = ("Create Account", "إنشاء الحساب"),
        ["AccessDenied"] = ("Access Denied", "غير مصرح بالدخول"),
        ["AccessDeniedMsg"] = ("You do not have permission to access this operation for your role.", "ليس لديك صلاحية للوصول إلى هذه العملية حسب دورك."),

        // Shop / BagStore
        ["PremiumPlasticBags"] = ("Premium Plastic Bags", "أكياس بلاستيك عالية الجودة"),
        ["CatalogSubtitle"] = ("Browse our high-quality rolls for industrial, commercial, and retail use.", "تصفح الرولات عالية الجودة للاستخدام الصناعي والتجاري والمنزلي."),
        ["MyCart"] = ("My Cart", "سلة المشتريات"),
        ["MyShoppingCart"] = ("My Shopping Cart", "سلة المشتريات"),
        ["ContinueShopping"] = ("Continue Shopping", "متابعة التسوق"),
        ["CartEmpty"] = ("Your cart is empty", "سلة المشتريات فارغة"),
        ["BrowseBagStore"] = ("Browse BagStore", "تصفح المتجر"),
        ["SearchProducts"] = ("Search products...", "ابحث عن المنتجات..."),
        ["AllCategories"] = ("All Categories", "كل الفئات"),
        ["PriceLowHigh"] = ("Price: Low to High", "السعر: من الأقل للأعلى"),
        ["PriceHighLow"] = ("Price: High to Low", "السعر: من الأعلى للأقل"),
        ["Search"] = ("Search", "بحث"),
        ["Availability"] = ("Availability", "التوفر"),
        ["InStockCount"] = ("in stock", "متوفر"),
        ["MadeToOrder"] = ("Made to Order", "تصنيع حسب الطلب"),
        ["Add"] = ("Add", "أضف"),
        ["Product"] = ("Product", "المنتج"),
        ["Size"] = ("Size", "المقاس"),
        ["Color"] = ("Color", "اللون"),
        ["WeightKg"] = ("Weight (kg)", "الوزن (كجم)"),
        ["Qty"] = ("Qty", "الكمية"),
        ["UnitPrice"] = ("Unit Price", "سعر الوحدة"),
        ["Total"] = ("Total", "الإجمالي"),
        ["Remove"] = ("Remove", "حذف"),
        ["Subtotal"] = ("Subtotal", "المجموع الفرعي"),
        ["ProceedToCheckout"] = ("Proceed to Checkout", "إتمام الطلب"),
        ["Checkout"] = ("Checkout", "إتمام الطلب"),
        ["CheckoutSubtitle"] = ("Complete your order and get your bags delivered.", "أكمل طلبك ليتم تجهيزه وتوصيله."),
        ["CustomerDetails"] = ("Customer Details", "بيانات العميل"),
        ["PaymentMethod"] = ("Payment Method", "طريقة الدفع"),
        ["CashOnDelivery"] = ("Cash on Delivery", "الدفع عند الاستلام"),
        ["CreditDebitCard"] = ("Credit/Debit Card", "بطاقة ائتمان / خصم"),
        ["MobileWallet"] = ("Mobile Wallet", "محفظة إلكترونية"),
        ["PaymentSecurityNote"] = ("Online payments are processed through a secure payment gateway; card data is never stored.", "تتم معالجة المدفوعات الإلكترونية عبر بوابة دفع آمنة؛ ولا يتم تخزين بيانات البطاقة أبدًا."),
        ["OrderSummary"] = ("Order Summary", "ملخص الطلب"),
        ["Shipping"] = ("Shipping", "الشحن"),
        ["TotalAmount"] = ("Total Amount", "المبلغ الإجمالي"),
        ["PlaceOrder"] = ("Place Order", "تأكيد الطلب"),
        ["NoOrdersYet"] = ("You have not placed any orders yet.", "لم تقم بإجراء أي طلبات بعد."),
        ["CancelOrder"] = ("Cancel Order", "إلغاء الطلب"),

        // Products (Admin)
        ["ProductManagement"] = ("Product Management – Plastic Bags Factory System", "إدارة المنتجات – نظام مصنع الأكياس البلاستيكية"),
        ["ProductManagementSub"] = ("Manage your product catalog, track inventory, and update pricing.", "إدارة كتالوج المنتجات ومتابعة المخزون وتحديث الأسعار."),
        ["AddProduct"] = ("Add Product", "إضافة منتج"),
        ["EditProduct"] = ("Edit Product", "تعديل منتج"),
        ["InventoryStatus"] = ("Inventory Status", "حالة المخزون"),
        ["Rolls"] = ("Rolls", "رول"),
        ["MaterialShortageAlert"] = ("Material Shortage Alert", "تنبيهات نقص المواد الخام"),
        ["RequiresAttention"] = ("Requires attention", "يتطلب انتباه"),
        ["ActiveProducts"] = ("Active Products", "المنتجات النشطة"),
        ["EstimatedRevenue"] = ("Estimated Sales Revenue", "الإيرادات المتوقعة"),
        ["Filter"] = ("Filter", "تصفية"),
        ["ProductName"] = ("Product Name", "اسم المنتج"),
        ["ProductType"] = ("Product Type", "نوع المنتج"),
        ["Price"] = ("Price", "السعر"),
        ["QuantityInStock"] = ("Quantity in Stock", "الكمية في المخزون"),
        ["AvailabilityStatus"] = ("Availability Status", "حالة التوفر"),
        ["Actions"] = ("Actions", "الإجراءات"),
        ["Edit"] = ("Edit", "تعديل"),
        ["Delete"] = ("Delete", "حذف"),
        ["SaveProduct"] = ("Save Product", "حفظ المنتج"),
        ["UpdateProduct"] = ("Update Product", "تحديث المنتج"),
        ["Cancel"] = ("Cancel", "إلغاء"),

        // Inventory & Procurement
        ["RawMaterialsProcurement"] = ("Raw Materials & Procurement", "المواد الخام والمشتريات"),
        ["RawMaterialsStock"] = ("Raw Materials Stock", "مخزون المواد الخام"),
        ["Material"] = ("Material", "المادة الخام"),
        ["InStock"] = ("In Stock", "المتوفر"),
        ["Threshold"] = ("Threshold", "الحد الأدنى"),
        ["Status"] = ("Status", "الحالة"),
        ["LowStockAlert"] = ("Low Stock Alert", "تنبيه نقص"),
        ["PurchaseOrders"] = ("Purchase Orders", "أوامر الشراء"),
        ["Supplier"] = ("Supplier", "المورد"),
        ["Receive"] = ("Receive", "استلام"),
        ["SendPurchaseOrder"] = ("Send Purchase Order", "إرسال أمر شراء"),
        ["AddRawMaterial"] = ("Add Raw Material", "إضافة مادة خام"),

        // Production & Attendance
        ["ProductionWorkforce"] = ("Production Monitoring & Workforce Attendance", "متابعة الإنتاج وحضور العمال"),
        ["ProductionTasks"] = ("Production Tasks", "مهام الإنتاج"),
        ["AssignProductionTask"] = ("Assign Production Task", "تعيين مهمة إنتاج"),
        ["AssignTask"] = ("Assign Task", "تعيين المهمة"),
        ["RecordAttendance"] = ("Record Attendance (Fingerprint / Manual)", "تسجيل الحضور (بصمة / يدوي)"),
        ["SaveAttendance"] = ("Save Attendance", "حفظ الحضور"),
        ["MyProductionTasks"] = ("My Assigned Production Tasks", "مهام الإنتاج المسندة إليّ"),
        ["Complete"] = ("Complete", "إتمام"),

        // Accounting
        ["AccountingTitle"] = ("Accounting, Salaries & Financial Reports", "المحاسبة والرواتب والتقارير المالية"),
        ["TotalSales"] = ("Total Sales (Invoices)", "إجمالي المبيعات (الفواتير)"),
        ["TotalSalaries"] = ("Total Calculated Salaries", "إجمالي الرواتب المحسوبة"),
        ["TotalPurchases"] = ("Total Supplier Payments", "إجمالي مدفوعات الموردين"),
        ["SalesInvoices"] = ("Sales Invoices", "فواتير المبيعات"),
        ["MarkPaid"] = ("Mark Paid", "تحديد كمدفوعة"),
        ["CalculatedSalaries"] = ("Calculated Worker Salaries", "رواتب العمال المحسوبة"),
        ["CalculateSalaryTitle"] = ("Calculate Salary from Attendance", "حساب الراتب من سجل الحضور"),
        ["CalculateSaveSalary"] = ("Calculate & Save Salary", "حساب وحفظ الراتب"),
        ["PaySupplier"] = ("Pay Supplier", "دفع مستحقات المورد"),
        ["RecordPayment"] = ("Record Payment", "تسجيل الدفع"),
        ["RecentAuditLogs"] = ("Recent Security Audit Logs", "سجل التدقيق الأمني الأخير"),

        // Supplier Portal
        ["SupplierPortalTitle"] = ("Supplier Portal – Purchase Orders", "بوابة الموردين – أوامر الشراء"),
        ["ConfirmPO"] = ("Confirm PO", "تأكيد الطلب"),
        ["Report"] = ("Report", "إبلاغ"),
    };

    public bool IsArabic => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("ar", StringComparison.OrdinalIgnoreCase);

    public string this[string key]
    {
        get
        {
            if (Translations.TryGetValue(key, out var pair))
                return IsArabic ? pair.Ar : pair.En;
            return key;
        }
    }
}
