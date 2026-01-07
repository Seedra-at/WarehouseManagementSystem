# WarehouseManagementSystem
\
## معلومات المشروع
- *المادة:* البرمجة المتقدمة
- *التاريخ:* 7/1/2026
- *اللغة:* C#
- 

## أعضاء الفريق

### الطالب الأول: [تيماء الرفاعي ]
المسؤوليات:
- إدارة التصنيفات والمنتجات
- نظام إدارة الملفات
- الاستثناءات المخصصة

الملفات المسؤول عنها:
- Models/Category.cs
- Models/Product.cs
- Services/CategoryService.cs
- Services/ProductService.cs
- Storage/FileManager.cs
- Exceptions/

### الطالب الثاني: [هديل القاضي ]
المسؤوليات:
- نظام الطلبيات ونقطة البيع
- Interfaces للدفع والشراء
- بناء الفواتير

الملفات المسؤول عنها:
- Models/Order.cs
- Models/OrderItem.cs
- Services/OrderService.cs
- Interfaces/

### الطالب الثالث: [سيدرا صليبي ]
المسؤوليات:
- إدارة المستخدمين
- نظام التقارير
- واجهة المستخدم

الملفات المسؤول عنها:
- Models/User.cs
- Services/UserService.cs
- Services/ReportService.cs
- UI/ConsoleUI.cs
- Program.cs

## بنى المعطيات المستخدمة

### List<T>
استخدمنا List لتخزين جميع البيانات (التصنيفات، المنتجات، الطلبيات، المستخدمين) لأنها:
- سهلة الاستخدام
- توفر عمليات الإضافة والحذف والبحث بكفاءة
- مناسبة لحجم البيانات المتوقع

### Struct (OrderItem)
استخدمنا struct لعناصر الطلب لأنها:
- بيانات صغيرة وبسيطة
- لا تحتاج للوراثة
- أداء أفضل في الذاكرة

## التقنيات المستخدمة

 Object-Oriented Programming (OOP)
 SOLID Principles (SRP, ISP)
 Interfaces (IPayment, IPurchase)
 Exceptions Handling
 Regular Expressions
 StringBuilder للفواتير
 DateTime للتواريخ
Sealed Class (User)
 Struct (OrderItem)
Binary Serialization للتخزين 
 Spectre.Console للواجهة

بيانات الدخول
اسم المستخدم: admin
كلمة المرور: admin123
المميزات:
إدارة التصنيفات
إدارة المنتجات
نقطة البيع (POS)
إدارة الطلبيات
إدارة حسابات الموظفين
تسجيل الدخول
التقارير (مبيعات شهرية - فواتير الزبائن)

تخزين دائم بالملفات
استثناءات مخصصة
واجهة Console جميلة
StringBuilder للفواتير
Interfaces للدفع والشراء
DateTime و Struct و Sealed Class
Regular Expressions
مبادئ OOP 
Category - تمثل التصنيفات
Product - تمثل المنتجات
Order - تمثل الطلبيات
User - تمثل المستخدمين (sealed class)
OrderItem - تمثل عناصر الطلب (struct)
الطرائق الرئيسية:
CategoryService:
AddCategory() - إضافة تصنيف جديد
UpdateCategory() - تعديل تصنيف
DeleteCategory() - حذف تصنيف
GetAllCategories() - استرجاع جميع التصنيفات
ProductService:
AddProduct() - إضافة منتج جديد
UpdateProduct() - تعديل منتج
UpdateStock() - تحديث المخزون
GetProductById() - البحث عن منتج
OrderService:
AddItem() - إضافة منتج للسلة (من IPurchase)
CompleteOrder() - إتمام عملية الشراء (من IPurchase)
GetOrdersByMonth() - استرجاع طلبيات شهر محدد
GetOrdersByCustomer() - استرجاع فواتير زبون
UserService:
Login() - تسجيل الدخول
AddUser() - إضافة مستخدم (للمدير فقط)
IsAdmin() - التحقق من الصلاحيات
ReportService:
GenerateMonthlyReport() - تقرير مبيعات شهرية
GenerateCustomerReport() - تقرير فواتير زبون
GenerateInventoryReport() - تقرير المخزون
FileManager:
SaveCategories() - حفظ التصنيفات
LoadCategories() - تحميل التصنيفات
وظائف مماثلة للمنتجات والطلبيات والمستخدمين
