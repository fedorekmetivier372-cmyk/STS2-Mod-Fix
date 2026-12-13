using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using Mono.Cecil;
using Mono.Cecil.Cil;

if (args.Length != 2) throw new ArgumentException("input.dll output.dll");
using var asm = AssemblyDefinition.ReadAssembly(args[0]);
var mod = asm.MainModule;
var t = mod.Types.Single(x=>x.FullName=="UndoAndRestartCode.ObjectGraphSnapshot");
var m = t.Methods.Single(x=>x.Name=="TryRestoreContainer" && x.Parameters.Count==4 && x.IsStatic && x.ReturnType.FullName=="System.Boolean");
var clone = t.Methods.Single(x=>x.Name=="Clone" && x.Parameters.Count==3 && x.IsStatic && x.ReturnType.FullName=="System.Object");
if (!m.Body.Instructions.Any(x=>x.Operand is MethodReference mr && mr.DeclaringType.FullName=="System.Collections.IList" && mr.Name=="Add")) throw new Exception("Unexpected original method");
if(m.Body.Instructions.Any(x=>x.Operand is MethodReference mr && mr.DeclaringType.FullName=="System.Array" && mr.Name=="Copy")) throw new Exception("Already patched");
var body=m.Body; body.InitLocals=true;
var il=body.GetILProcessor(); var first=body.Instructions[0];
var ar=mod.ImportReference(typeof(Array));
VariableDefinition Local(TypeReference type) {var v=new VariableDefinition(type);body.Variables.Add(v);return v;}
var d=Local(ar);var s=Local(ar);var tmp=Local(ar);var i=Local(mod.TypeSystem.Int32);
MethodReference Method(Type owner,string name,params Type[] args)=>mod.ImportReference(owner.GetMethod(name,args)??throw new Exception(name));
var rank=Method(typeof(Array),"get_Rank");var length=Method(typeof(Array),"get_Length");var lower=Method(typeof(Array),"GetLowerBound",typeof(int));var get=Method(typeof(Array),"GetValue",typeof(int));var set=Method(typeof(Array),"SetValue",typeof(object),typeof(int));var shallow=Method(typeof(Array),"Clone");
var copy=Method(typeof(Array),"Copy",typeof(Array),typeof(Array),typeof(int));var getType=Method(typeof(object),"GetType");var dictSet=Method(typeof(Dictionary<object,object>),"set_Item",typeof(object),typeof(object));
var fail=Instruction.Create(OpCodes.Ldc_I4_0);var loop=Instruction.Create(OpCodes.Ldloc,i);var test=Instruction.Create(OpCodes.Ldloc,i);var done=Instruction.Create(OpCodes.Ldloc,tmp);
void Add(OpCode op)=>il.InsertBefore(first,Instruction.Create(op));
void A(OpCode op,object value)=>il.InsertBefore(first,value switch {Instruction target=>Instruction.Create(op,target),VariableDefinition v=>Instruction.Create(op,v),MethodReference mr=>Instruction.Create(op,mr),TypeReference tr=>Instruction.Create(op,tr),_=>throw new Exception("operand")});
void Mark(Instruction x)=>il.InsertBefore(first,x);
Add(OpCodes.Ldarg_0);A(OpCodes.Isinst,ar);A(OpCodes.Stloc,d);A(OpCodes.Ldloc,d);A(OpCodes.Brfalse,first);
Add(OpCodes.Ldarg_1);A(OpCodes.Isinst,ar);A(OpCodes.Stloc,s);A(OpCodes.Ldloc,s);A(OpCodes.Brfalse,fail);
A(OpCodes.Ldloc,d);A(OpCodes.Callvirt,getType);A(OpCodes.Ldloc,s);A(OpCodes.Callvirt,getType);A(OpCodes.Bne_Un,fail);
A(OpCodes.Ldloc,d);A(OpCodes.Callvirt,rank);Add(OpCodes.Ldc_I4_1);A(OpCodes.Bne_Un,fail);
A(OpCodes.Ldloc,s);A(OpCodes.Callvirt,rank);Add(OpCodes.Ldc_I4_1);A(OpCodes.Bne_Un,fail);
A(OpCodes.Ldloc,d);Add(OpCodes.Ldc_I4_0);A(OpCodes.Callvirt,lower);A(OpCodes.Brtrue,fail);
A(OpCodes.Ldloc,s);Add(OpCodes.Ldc_I4_0);A(OpCodes.Callvirt,lower);A(OpCodes.Brtrue,fail);
A(OpCodes.Ldloc,d);A(OpCodes.Callvirt,length);A(OpCodes.Ldloc,s);A(OpCodes.Callvirt,length);A(OpCodes.Bne_Un,fail);
// Stage all cloned values before touching the live array, preserving its identity.
A(OpCodes.Ldloc,s);A(OpCodes.Callvirt,shallow);A(OpCodes.Castclass,ar);A(OpCodes.Stloc,tmp);
Add(OpCodes.Ldarg_3);A(OpCodes.Ldloc,s);A(OpCodes.Ldloc,d);A(OpCodes.Callvirt,dictSet);
Add(OpCodes.Ldc_I4_0);A(OpCodes.Stloc,i);A(OpCodes.Br,test);
// stack: tmp, Clone(source[i],owner,visited), i
Mark(loop);Add(OpCodes.Pop);A(OpCodes.Ldloc,tmp);A(OpCodes.Ldloc,s);A(OpCodes.Ldloc,i);A(OpCodes.Callvirt,get);Add(OpCodes.Ldarg_2);Add(OpCodes.Ldarg_3);A(OpCodes.Call,clone);A(OpCodes.Ldloc,i);A(OpCodes.Callvirt,set);
A(OpCodes.Ldloc,i);Add(OpCodes.Ldc_I4_1);Add(OpCodes.Add);A(OpCodes.Stloc,i);
Mark(test);A(OpCodes.Ldloc,s);A(OpCodes.Callvirt,length);A(OpCodes.Blt,loop);
Mark(done);A(OpCodes.Ldloc,d);A(OpCodes.Ldloc,d);A(OpCodes.Callvirt,length);A(OpCodes.Call,copy);Add(OpCodes.Ldc_I4_1);Add(OpCodes.Ret);
Mark(fail);Add(OpCodes.Ret);
body.MaxStackSize=Math.Max(body.MaxStackSize,8);
asm.Write(args[1]);Console.WriteLine("Patched only ObjectGraphSnapshot.TryRestoreContainer: "+args[1]);
