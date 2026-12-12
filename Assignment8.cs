using System;
using System.Collections.Generic;
using System.Text;

namespace paymenttask
{

    // Question 1
    // a) A class is a reference type, so copying a class variable copies the reference
    // to the same object. A struct is a value type, so copying a struct variable
    // creates an independent copy of its value.
    //
    // Classes and structs also differ in their default parameterless constructors.
    // If you define a constructor for a class, C# does not automatically provide
    // a parameterless constructor. A struct still has a default parameterless
    // initialization. In modern C#, you can also define a parameterless constructor
    // for a struct.

    // b) Classes are often more suitable for large applications because they support
    // inheritance and reference semantics. Different parts of a program can refer to
    // the same object, so changes to that object can be shared. Structs are value
    // types and do not support inheritance from another class, so they are generally
    // better suited to small, simple values.

    internal class Assignment8
    {

    }


    // Q1- The parent Class Is Shipment

    public class Shipment
    {
        public string TrackingCode { get; set; }
    }

    // Q2- The child Class Is ExpressShipment
    // Q3- the child class inherits the TrackingCode 
    // Q4- // Inheritance avoids duplicating the same code in multiple classes.
    // Shared members are written once in a base class and inherited by derived classes.
    // Changes to the shared code can then be made in one place.

    public class ExpressShipment : Shipment
    {
        public string ExtraFace { get; set; }
    }
}
