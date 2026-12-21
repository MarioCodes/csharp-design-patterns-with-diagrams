## Composite pattern
Permite componer objetos en estructuras de árbol y trabajar con ellas como si fueran objetos individuales.  
Es la solución habitual para casi cualquier problema que necesite construir un árbol.  

* `Component` declara las operaciones comunes para objetos simples y compuestos
* `Leaf` es el final de una rama. No tiene hijos y suele hacer el trabajo real
* `Node` tiene hijos. Delega el trabajo en ellos y junta el resultado

*code example - how to use it*
~~~ csharp
var tree = new Node();
var branch1 = new Node();
branch1.Add(new Leaf());
branch1.Add(new Leaf());

var branch2 = new Node();
branch2.Add(new Leaf());

tree.Add(branch1);
tree.Add(branch2);

// el cliente no necesita saber si es una hoja o un árbol
Console.WriteLine(tree.Operation());
// Branch(Branch(Leaf+Leaf)+Branch(Leaf))
~~~
