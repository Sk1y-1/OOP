```mermaid
classDiagram
    class Form {
        <<WinForms>>
    }
 
    class Form1 {
        -editor : MyEditor$
        -table : MyTable?
        -shapeToolItems : List~ToolStripItem~
        -InitShapeTools()
        -LoadEmbeddedImage(fileName) Image$
        +Form1_MouseDown(sender, e)
        +Form1_MouseMove(sender, e)
        +Form1_MouseUp(sender, e)
        #OnPaint(e)
        -ShapeTool_Click(sender, e)
        -Editor_TypeChanged(sender, e)
        -UpdateToolChecks()
        -objectToolStripMenuItem_DropDownOpening(sender, e)
        -таблицяToolStripMenuItem_Click(sender, e)
        -зберегтиToolStripMenuItem_Click(sender, e)
    }
 
    class MyTable {
        -grid : DataGridView
        +ShowShapes(shapes)
    }
 
    class MyEditor {
        <<Singleton>>
        -lazy : Lazy~MyEditor~$
        -shapes : Shape[120]
        -count : int
        -current : Shape?
        -drawing : bool
        -currentShape : ShapeInfo
        -MyEditor()
        +Instance : MyEditor$
        +Shapes : IReadOnlyList~Shape~
        +CurrentShape : ShapeInfo
        +TypeChanged : event
        +MouseDown(x, y)
        +MouseMove(x, y) bool
        +MouseUp(x, y)
        +Draw(g)
    }
 
    class ShapeInfo {
        <<record>>
        +Name : string
        +Icon : string
        +Create : Func~int,int,int,int,Shape~
    }
 
    class ShapeCatalog {
        <<static>>
        +Items : IReadOnlyList~ShapeInfo~$
    }
 
    class ShapeSave {
        <<static>>
        +Save(shapes, path)$
    }
 
    class Shape {
        <<abstract>>
        +Name : string*
        +X1 : int
        +Y1 : int
        +X2 : int
        +Y2 : int
        +Draw(g, rubber)*
    }
 
    class PointShape {
        +Draw(g, rubber)
    }
    class LineShape {
        +Draw(g, rubber)
    }
    class RectangleShape {
        +isFilled : bool
        +Draw(g, rubber)
    }
    class EllipseShape {
        +Draw(g, rubber)
    }
    class NodeLineShape {
        +Draw(g, rubber)
    }
    class CubeCascadeShape {
        +Draw(g, rubber)
    }
 
    Form <|-- Form1
    Form <|-- MyTable
 
    Shape <|-- PointShape
    Shape <|-- LineShape
    Shape <|-- RectangleShape
    Shape <|-- EllipseShape
    Shape <|-- NodeLineShape
    Shape <|-- CubeCascadeShape
 
    Form1 ..> MyEditor : використовує
    Form1 o-- "0..1" MyTable : відкриває
    Form1 ..> ShapeCatalog : будує меню
    Form1 ..> ShapeSave : зберігає CSV
    MyEditor "1" *-- "0..120" Shape
    MyEditor --> ShapeInfo : CurrentShape
    ShapeCatalog "1" *-- "1..*" ShapeInfo
    ShapeInfo ..> Shape : створює
    MyTable ..> Shape : відображає
    ShapeSave ..> Shape : записує
 
    NodeLineShape ..> LineShape : композиція
    NodeLineShape ..> EllipseShape : композиція
    CubeCascadeShape ..> LineShape : композиція
    CubeCascadeShape ..> RectangleShape : композиція
```
 
