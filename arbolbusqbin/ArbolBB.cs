using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arbolbusqbin {
    internal class ArbolBB {
        private Nodo Raiz {  get; set; }
        public ArbolBB() {
            Raiz = null;
        }
        public void Insertar(int v) {
            Raiz = InsertarRecursivo(Raiz, v);
        }
        private Nodo InsertarRecursivo(Nodo r, int valor) {
            if (r == null) {
                return new Nodo(valor);
            } else if (valor < r.Dato) {
                r.Izq = InsertarRecursivo(r.Izq, valor);
            } else if (valor > r.Dato) {
                r.Der = InsertarRecursivo(r.Der, valor);
            }
            return r;
        }

        public void RecorrerInOrden() {
            RecorrerInOrdenRec(Raiz);
        }
        public void RecorrerInOrdenRec(Nodo r) {
            if (r != null) {
                RecorrerInOrdenRec(r.Izq);
                Console.Write(r.Dato + " ");
                RecorrerInOrdenRec(r.Der);
            }
        }

        //TODO: regresa true si el valor esta en el arbol
        public bool Buscar(int v) {
            return BuscarRecursivo(Raiz, v);
        }
        private bool BuscarRecursivo(Nodo r, int valor) {
            if (r == null) {
                return false;
            } if (valor==r.Dato) {
                return true;
            } else if (valor < r.Dato) {
                return BuscarRecursivo(r.Izq, valor);
            } else{
                return BuscarRecursivo(r.Der, valor);
            }
        }
    }
}
