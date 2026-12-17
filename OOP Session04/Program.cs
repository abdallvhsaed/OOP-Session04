namespace OOP_Session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions
            /*
                Q1 - Abstraction:
                a) ما هو التجريد (Abstraction) في البرمجة كائنية التوجه (OOP)؟
                   هو إخفاء التفاصيل الداخلية المعقدة للتنفيذ وإظهار الجوانب والخصائص أو السلوكيات الضرورية فقط للمستخدم أو الكائنات الأخرى.

                b) لماذا يُعد التجريد أحد الأعمدة الأربعة الأساسية لـ OOP؟
                   لأنه يقلل التعقيد، ويفصل "ماذا يفعل الكائن" (What it does) عن "كيف يفعله" (How it does it)، مما يسهل الصيانة والتطوير وتوسيع النظام دون كسر الكود المعتمد عليه.

                Q2 - Abstract Classes vs. Interfaces:
                a) ما الفرق بين Abstract Class و Interface؟
                   - Abstract Class: يمكن أن يحتوي على حقول (Fields)، وخصائص، ودوال منفذة (Concrete) وأخرى مجردة (Abstract)، وConstructors، ومحددات وصول متنوعة، ويُستخدم لعلاقة "Is-A" قوية مع حالة مشتركة.
                   - Interface: يحدد عقداً (Contract) من الخصائص والدوال (ويمكن أن يحتوي على تنفيذ افتراضي في إصدارات C# الحديثة)، ويُستخدم لتحديد قدرات أو سلوكيات يمكن أن تشترك فيها أنواع مختلفة حتى لو لم تجمعها شجرة وراثة واحدة.

                b) متى تختار Interface بدلاً من Abstract Class؟
                   - عندما تريد تطبيق تعدد الأشكال (Polymorphism) عبر كلاسات غير مرتبطة وراثياً أو من فروع مختلفة.
                   - عندما يحتاج الكلاس إلى تبنّي أكثر من قدرة/دور (مثل ITrackable و IInsurable معاً).
                   - عندما تركز على "ماذا يستطيع الكائن أن يفعل" أكثر من مشاركة حالة أو بيانات أساسية.

                c) هل يمكن لكلاس أن يرث من عدة Abstract Classes؟ وهل يمكنه تطبيق عدة Interfaces؟
                   - في C# لا يمكن للكلاس أن يرث من أكثر من Abstract Class واحد (لا توجد وراثة متعددة للكلاسات).
                   - نعم، يمكن للكلاس تطبيق عدة Interfaces في الوقت نفسه.
              */
            #endregion
            #region Practical Questions
            // a, b, c: Create shipments
            var standard = new StandardShipment(
                trackingCode: "SH001",
                description: "Laptop",
                weight: 9m,
                deliveryFee: 50m,
                destination: new DeliveryAddress("Egypt", "Cairo", "Tahrir St"));

            var express = new ExpressShipment(
                trackingCode: "SH002",
                description: "Smartphone",
                weight: 4m,
                deliveryFee: 50m,
                extraFee: 30m,
                destination: new DeliveryAddress("Egypt", "Giza", "Haram St"));

            var international = new InternationalShipment(
                trackingCode: "SH003",
                description: "Camera Kit",
                weight: 8m,
                deliveryFee: 100m,
                destinationCountry: "Germany",
                destination: new DeliveryAddress("Germany", "Berlin", "Alexanderplatz"));

            // d: Add all shipments to DeliveryCenter
            var center = new DeliveryCenter();
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // e: Print all shipment details
            center.PrintAllShipments();

            // f: Print tracking status of every shipment
            center.PrintTrackingStatuses();

            // g: Print insurance cost of every shipment
            center.PrintAllInsurances();

            // h: Store in ITrackable[] and print tracking statuses
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable t in trackables)
            {
                _ = t.GetTrackingStatus();
            }

            // i: Store in IInsurable[] and print insurance values
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable i in insurables)
            {
                _ = i.CalculateInsurance();
            }

            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            #endregion

        }
    }
}
