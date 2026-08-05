// Este codigo ha sido generado por el modulo psexport 20180802-w32 de PSeInt.
// Es posible que el codigo generado no sea completamente correcto. Si encuentra
// errores por favor reportelos en el foro (http://pseint.sourceforge.net).

using System;

namespace PSeInt {
	class holamundo {

		static void Main(string[] args) {
			double altura;
			double area;
			double base;
			Console.WriteLine("Inscribe la base");
			base = Double.Parse(Console.ReadLine());
			Console.WriteLine("Inscribe la altura");
			altura = Double.Parse(Console.ReadLine());
			area = (base*altura)/2;
			Console.WriteLine("El area es:"+area);
		}

	}

}

