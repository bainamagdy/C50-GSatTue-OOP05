using C50_GSatTue_OOP01;
using C50_GSatTue_OOP02;
using C50_GSatTue_OOP03;
using C50_GSatTue_OOP04;
using C50_GSatTue_OOP05;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
#region  PART01,Q01
//Q1 Overloading, Overriding, and Binding
//a) What is the difference between Method Overloading and Method Overriding?
//Method Overloading: Creating more than one method with the same name but with different parameters(different number, types, or order of parameters).
//Method Overriding: Changing the implementation of an inherited method in a derived class.

//b) What is the difference between Static Binding and Dynamic Binding?
//Static binding happens at compile time, such as method overloading.
//Dynamic binding happens at runtime, such as method overriding and interface method implementation





#endregion


#region PART01,Q02
//a) What is the purpose of the sealed keyword when applied to a class?
// The sealed keyword prevents other classes from inheriting from a class, so its implementation cannot be extended or changed through inheritance

//b) What is the difference between a sealed class and a sealed method?
//Sealed Class: A sealed class cannot be inherited.
//Sealed Method: A sealed method can be inherited, but it cannot be overridden in further derived classes.

//c) Can a sealed method be overridden? Why?
//no, it can't because the keyword sealed prevent derived  classes from  override it 


#endregion

#region PART02 MAIN

DeliveryCenter d1 = new DeliveryCenter();



StandardShipment shipment1 = new StandardShipment(
    "SH001", "Laptop", 3, 80, "Cairo", "Nasr City", 10, Status.Ready);

ExpressShipment expressShipment = new ExpressShipment(
    "SH002", "Mobile Phone", 2, 60, "Cairo", "Maadi", 15, 30, Status.OutForDelivery);

InternationalShipment internationalShipment = new InternationalShipment(
    "SH003", "Television", 8, 120, "Giza", "Dokki", 20, 100, "Germany", Status.Delivered);



d1.AddShipment(shipment1);
d1.AddShipment(expressShipment);
d1.AddShipment(internationalShipment);



#region OOP05,PART02,Q07
DeliveryUtilities.PrintSystemTitle();
#endregion

d1.PrintAllShipments();


DeliveryUtilities.PrintSeparator();
Console.WriteLine("Tracking Status");
ITrackable[] trackableShipments = { shipment1, expressShipment, internationalShipment };
d1.PrintTrackingStatuses(trackableShipments);

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Insurance");
IInsurable[] insurableShipments = { shipment1, expressShipment, internationalShipment };
d1.PrintTrackingStatuses(insurableShipments);

DeliveryUtilities.PrintSeparator();
Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

#region OOP05,PART02,Q01
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Assignment vs. Copy");

// Assignment: shipment1 and shipment2 reference the same object.
Shipment shipment2 = shipment1;

// CopyShipment creates a separate object with the same values.
Shipment shipment3 = shipment1.CopyShipment();

shipment2.Description = "Laptop (changed through shipment2)";

Console.WriteLine($"shipment1 description: {shipment1.Description}");
Console.WriteLine($"shipment2 description: {shipment2.Description}");
Console.WriteLine($"shipment3 description: {shipment3.Description}");
Console.WriteLine($"shipment1 and shipment2 same object: {ReferenceEquals(shipment1, shipment2)}");
Console.WriteLine($"shipment1 and shipment3 same object: {ReferenceEquals(shipment1, shipment3)}");
#endregion

#region OOP05,PART02,Q02
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Shallow Copy");

Shipment shallowCopy = shipment1.ShallowCopy();

Console.WriteLine($"shipment1 and shallowCopy same object: {ReferenceEquals(shipment1, shallowCopy)}");
Console.WriteLine($"Destination same object: {ReferenceEquals(shipment1.Destination, shallowCopy.Destination)}");

Console.WriteLine($"Before change - shipment1 address: {shipment1.Destination.GetFullAddress()}");
Console.WriteLine($"Before change - shallowCopy address: {shallowCopy.Destination.GetFullAddress()}");

// Changing the address through shallowCopy also affects shipment1 because both reference the same DeliveryAddress object.
shallowCopy.Destination.City = "Alexandria";
shallowCopy.Destination.Street = "Stanley";
shallowCopy.Destination.BuildingNumber = 25;

Console.WriteLine($"After change - shipment1 address: {shipment1.Destination.GetFullAddress()}");
Console.WriteLine($"After change - shallowCopy address: {shallowCopy.Destination.GetFullAddress()}");
#endregion

#region OOP05,PART02,Q03
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Deep Copy");

StandardShipment originalShipment = new StandardShipment(
    "SH004", "Monitor", 4, 90, "Cairo", "Nasr City", 10, Status.Ready);
Shipment deepCopy = originalShipment.DeepCopy();

Console.WriteLine($"Before change - Original: {originalShipment.Destination.City} | Copied: {deepCopy.Destination.City}");

deepCopy.Destination.City = "Giza";

Console.WriteLine($"After changing copied address - Original: {originalShipment.Destination.City} | Copied: {deepCopy.Destination.City}");
Console.WriteLine($"Same Shipment object? {ReferenceEquals(originalShipment, deepCopy)}");
Console.WriteLine($"Same DeliveryAddress object? {ReferenceEquals(originalShipment.Destination, deepCopy.Destination)}");
#endregion

#region OOP05,PART02,Q04
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Static Field - TotalShipmentsCreated");
Console.WriteLine($"Total shipments created so far: {Shipment.TotalShipmentsCreated}");

StandardShipment extraShipment = new StandardShipment(
    "SH005", "Keyboard", 1, 40, "Cairo", "Heliopolis", 5, Status.Ready);

Console.WriteLine($"Total shipments created after adding SH005: {Shipment.TotalShipmentsCreated}");
#endregion

#region OOP05,PART02,Q06
DeliveryUtilities.PrintSeparator();
Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
#endregion

#region OOP05,PART02,Q08
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Extension Methods");
Console.WriteLine(shipment1.GetSummary());
Console.WriteLine($"Is SH001 Delivered? {shipment1.IsDelivered()}");
Console.WriteLine(internationalShipment.GetSummary());
Console.WriteLine($"Is SH003 Delivered? {internationalShipment.IsDelivered()}");
#endregion

#region OOP05,PART02,Q09
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Partial Shipment Class - Tracking");
Console.WriteLine(extraShipment.GetTrackingStatus());
extraShipment.UpdateTrackingStatus(Status.OutForDelivery);
Console.WriteLine(extraShipment.GetTrackingStatus());
#endregion

#region OOP05,PART02,Q10
DeliveryUtilities.PrintSeparator();
Console.WriteLine("Partial Method");
extraShipment.UpdateTrackingStatus(Status.Delivered);
Console.WriteLine(extraShipment.GetTrackingStatus());
#endregion

#endregion
#region OOP04 , PART01 ,Q01
//a) What is Abstraction in Object-Oriented Programming?
//Abstraction is hiding the implementation details from the user and showing only the essential features.

//b) Why is abstraction considered one of the four pillars of OOP?
//Because abstraction helps reduce complexity by hiding unnecessary implementation details


#endregion


#region OOP04, PART01, Q02

// a) What is the difference between an Abstract Class and an Interface?
//
// Abstract Class:
// - It can contain both implemented and abstract methods.
// - It can have constructors.
// - It can have fields.
// - It supports different access modifiers (public, private, protected, and internal).
// - A class can inherit from only one base class.
// - It provides common functionality and shared behavior.
//
// Interface:
// - It cannot have instance constructors.
// - Its members are public by default.
// - A class can implement multiple interfaces.
// - It represents a contract that implementing classes must follow.
// - It cannot contain instance fields.

//b) When would you choose an Interface instead of an Abstract Class?
//I choose an Interface when different classes need to implement the same contract, but they don't necessarily share the same implementation or inheritance relationship.

//c) Can a class inherit from multiple abstract classes? no,it can not inherit from multiple abstract classes --Can it implement multiple interfaces? yes,can implement multiple interfaces



#endregion



#region OOP05,PART01,Q01

// a) What happens when you assign one object variable to another object variable?
// The reference of the first object is copied to the second variable.
// Both variables refer to the same object in the Heap.

// b) Does assigning one object to another create a new object? Explain.
// No, it doesn't, because objects are reference types.
// It copies the reference, not the object itself.
// Both variables refer to the same object in the Heap.

// c) What is the difference between copying an object and copying its reference?
// Copying an object creates a new object in a different memory location in the Heap,
// with the same data as the original object.
// Copying the reference means both variables refer to the same object in the Heap,
// so changes made through one variable will affect the same object seen by the other variable.
#endregion

#region OOP05,PART01,Q02
// a) What is a Shallow Copy?
// Shallow Copy creates a new object in a different memory location in the Heap,
// but copies the reference-type members as references only.

// b) What is a Deep Copy?
// Deep Copy creates a new object in a different memory location in the Heap,
// and also creates separate copies of its reference-type members.

// c) What happens to reference-type members when a Shallow Copy is created?
// Their references are copied, so both objects refer to the same nested objects in the Heap.

// d) What happens to reference-type members when a Deep Copy is created?
// New copies of the reference-type members are created in different memory locations in the Heap,
// so each object has its own separate nested objects.

// e) Give one situation where Deep Copy would be safer than Shallow Copy.
// Deep Copy is safer when an object contains reference-type members,
// and we need to modify the copied object without affecting the original object.
// Because Deep Copy creates separate copies of nested objects,
// while Shallow Copy copies only the references to them.
#endregion


#region OOP05,PART01,Q03
// a) What is a static field, and how is it different from an instance field?
// A static field belongs to the class itself, not to a specific object.
// It is shared by all instances of the class.
// It is created only once and exists as long as the type is loaded.
// An instance field belongs to each object, so every object has its own copy.

// b) What is a static method? Can a static method directly access instance members?
// A static method belongs to the class itself, not to a specific object.
// We can call it using the class name without creating an object.
// A static method cannot directly access instance members because
// it does not belong to a specific object.

// c) What is a static constructor, and when is it executed?
// A static constructor is used to initialize static members.
// It is executed automatically only once before the type is used for the first time.
// It does not take parameters and cannot have an access modifier.

// d) What is a static class? Can you create an object from a static class?
// A static class is a class that contains only static members.
// We cannot create an object from a static class.
// We access its members directly using the class name.
#endregion


#region OOP05,PART01,Q04

// a) What is an Extension Method?
// An Extension Method allows us to add new methods to an existing type
// without modifying its original source code.
// It must be a static method inside a non-generic static class.

// b) What keyword must be used in the first parameter of an extension method?
// The "this" keyword must be used in the first parameter.

// c) Where must an extension method be declared?
// It must be declared inside  static class.

// d) Can an extension method access private members of the class it extends?
// No, it cannot directly access private members of the class it extends.
// It can only access public members through the instance parameter.
#endregion


#region OOP05,PART01,Q05
// a) What is a Partial Class?
// A Partial Class allows us to split one class into multiple files.
// All files represent the same class.

// b) Why would a developer split one class into multiple files?
// To organize the code, make it easier to maintain,
// and allow multiple developers to work on different parts of the same class.

// c) What is a Partial Method?
// A Partial Method is a method declared in one part of a partial class
// and optionally implemented in another part of the same partial class.

// d) What happens if a declared partial method has no implementation?
// the compiler removes its declaration and all calls to it.
#endregion





