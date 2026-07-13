using AbstraindoCelular.Models;    

Nokia nokia = new Nokia(
     "11999999999",
    "Nokia 3310",
    "123456",
    32
);


Iphone iphone = new Iphone(
    "11888888888",
    "iPhone 15",
    "654321",
    256
);

nokia.InstalarAplicativo("WhatsApp");
iphone.InstalarAplicativo("Instagram"); 