using System;
using System.Collections.Generic;

namespace PCAxis.Paxiom.Operations
{

    public class Pivot : PlugIn.IPlugIn, IPXOperation
    {

        public string Description
        {
            get
            {
                return "Pivot operation";
            }
        }

        public Guid Id
        {
            get
            {
                return new Guid("EBF6C7ED-60B6-4c6a-86D3-72C11FD6BEEB");
            }
        }

        public void Initialize(PlugIn.IPlugInHost host, Dictionary<string, string> configuration)
        {

        }

        public string Name
        {
            get
            {
                return "Pivot";
            }
        }

        public void Terminate()
        {

        }

        /// <summary>
        /// Implementation of IPXOperation Execute function
        /// </summary>
        /// <param name="lhs"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel lhs, object rhs)
        {
            if (!(rhs is PivotDescription[]))
            {
                // TODO skicka Argument exception
                throw new Exception("Paramater not suported");
            }

            return Execute(lhs, (PivotDescription[])rhs);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        private bool NoPivot(PXModel oldModel, PivotDescription[] rhs)
        {
            bool shouldPivot = true;
            // Check to see if operation must be applied
            int hCount = -1;
            int sCount = -1;
            for (int i = 0, loopTo = rhs.Length - 1; i <= loopTo; i++)
            {
                if (rhs[i].VariablePlacement == PlacementType.Heading)
                {
                    hCount += 1;
                    if (hCount >= oldModel.Meta.Heading.Count)
                    {
                        shouldPivot = false;
                        break;
                    }
                    if (!(string.Compare(rhs[i].VariableName, oldModel.Meta.Heading[hCount].Name) == 0))
                    {
                        shouldPivot = false;
                        break;
                    }
                }
                else
                {
                    sCount += 1;
                    if (sCount >= oldModel.Meta.Stub.Count)
                    {
                        shouldPivot = false;
                        break;
                    }
                    if (!(string.Compare(rhs[i].VariableName, oldModel.Meta.Stub[sCount].Name) == 0))
                    {
                        shouldPivot = false;
                        break;
                    }
                }
            }
            return shouldPivot;
        }

        /// <summary>
        /// Execute function handling the typecasted rhs
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="rhs"></param>
        /// <returns></returns>
        /// <remarks></remarks>
        public PXModel Execute(PXModel oldModel, PivotDescription[] rhs)
        {

            if (oldModel.Meta.Variables.Count != rhs.Length)
            {
                throw new PXOperationException("The number of variables dose not match");
            }


            if (NoPivot(oldModel, rhs))
            {
                return oldModel;
            }

            var newModel = oldModel.CreateCopy();
            var newMeta = newModel.Meta;
            var newData = newModel.Data;

            var oldMeta = oldModel.Meta;
            var oldData = oldModel.Data;

            // Rebuild Stub/Heading/Variables collections
            newMeta.Variables.Clear();
            newMeta.Stub.Clear();
            newMeta.Heading.Clear();

            PivotDescription description;
            Variable @var;
            for (int i = 0, loopTo = rhs.Length - 1; i <= loopTo; i++)
            {
                description = rhs[i];
                @var = oldMeta.Variables.GetByName(description.VariableName).CreateCopyWithValues();
                @var.Placement = description.VariablePlacement;

                newMeta.AddVariable(@var);
            }

            newData.SetMatrixSize(newMeta.GetRowCount(), newMeta.GetRowLength());

            // Matrisordningen old
            var newOrder = new string[newMeta.Variables.Count];
            int index = 0;
            for (int i = newMeta.Heading.Count - 1; i >= 0; i -= 1)
            {
                newOrder[index] = newMeta.Heading[i].Name;
                index += 1;
            }
            for (int i = newMeta.Stub.Count - 1; i >= 0; i -= 1)
            {
                newOrder[index] = newMeta.Stub[i].Name;
                index += 1;
            }

            // Ber�knar hj�lpmatriser new
            var npm = new int[newMeta.Variables.Count];

            npm[0] = 1;
            for (int i = 1, loopTo1 = newOrder.Length - 1; i <= loopTo1; i++)
                npm[i] = npm[i - 1] * newMeta.Variables.GetByName(newOrder[i - 1]).Values.Count;

            // Matrisordningen old
            var oldOrder = new string[newMeta.Variables.Count];
            index = 0;
            int tIndex;
            for (int i = oldMeta.Heading.Count - 1; i >= 0; i -= 1)
            {
                oldOrder[index] = oldMeta.Heading[i].Name;
                index += 1;
            }
            tIndex = index;
            for (int i = oldMeta.Stub.Count - 1; i >= 0; i -= 1)
            {
                oldOrder[index] = oldMeta.Stub[i].Name;
                index += 1;
            }

            // Ber�knar hj�lpmatriser old
            var opmA = new int[oldMeta.Variables.Count];
            var opmB = new int[oldMeta.Variables.Count];

            for (int i = 0, loopTo2 = oldOrder.Length - 1; i <= loopTo2; i++)
            {
                if (i == 0)
                {
                    opmA[0] = oldMeta.Variables.GetByName(oldOrder[i]).Values.Count;
                }
                else if (i == tIndex)
                {
                    opmA[i] = oldMeta.Variables.GetByName(oldOrder[i]).Values.Count;
                }
                else
                {
                    opmA[i] = opmA[i - 1] * oldMeta.Variables.GetByName(oldOrder[i]).Values.Count;
                }
                opmB[i] = oldMeta.Variables.GetByName(oldOrder[i]).Values.Count;
            }

            // Sorterar new hj�lptatrisen
            var tmp = new int[npm.Length];
            int k = 0;
            for (int i = 0, loopTo3 = oldOrder.Length - 1; i <= loopTo3; i++)
            {
                k = GetIndex(newOrder, oldOrder[i]);
                tmp[i] = npm[k];
            }
            npm = tmp;

            int pf;
            int cc = oldData.MatrixColumnCount;
            for (int i = 0, loopTo4 = oldData.MatrixSize - 1; i <= loopTo4; i++)
            {
                index = 0;
                pf = 1;
                for (int j = 0, loopTo5 = oldOrder.Length - 1; j <= loopTo5; j++)
                {
                    if (j < tIndex)
                    {
                        index += i % cc / pf % opmB[j] * npm[j];
                    }
                    else
                    {
                        if (j == tIndex)
                        {
                            pf = 1;
                        }
                        index += i / cc / pf % opmB[j] * npm[j];
                    }
                    pf = opmA[j];
                }
                newData.WriteElement(index, oldData.ReadElement(i));
                newData.WriteDataNoteCellElement(index, oldData.ReadDataCellNoteElement(i));

            }

            newModel.Data.CurrentIndex = oldModel.Data.CurrentIndex;

            if (oldMeta.ContentVariable is not null)
            {
                newMeta.ContentVariable = newMeta.Variables.GetByCode(oldMeta.ContentVariable.Code);
            }

            // newModel = New PXModel(newMeta, newData)
            newModel.Meta.CreateTitle();
            newModel.IsComplete = true;

            return newModel;
        }

        private static int GetIndex(string[] variables, string variableName)
        {
            int index = 0;

            var loopTo = variables.Length - 1;
            for (index = 0; index <= loopTo; index++)
            {
                if (string.Compare(variables[index], variableName) == 0)
                {
                    break;
                }
            }

            return index;
        }

        #region Quick functions
        public PXModel PivotCW(PXModel mModel)
        {
            var meta = mModel.Meta;
            var pd = new PivotDescription[meta.Variables.Count];
            int index = 0;

            if (meta.Stub.Count == 0)
            {
                for (int i = 0, loopTo = meta.Heading.Count - 2; i <= loopTo; i++)
                {
                    pd[index] = new PivotDescription(meta.Heading[i].Name, PlacementType.Heading);
                    index += 1;
                }
                pd[index] = new PivotDescription(meta.Heading[meta.Heading.Count - 1].Name, PlacementType.Stub);
            }

            else if (meta.Heading.Count == 0)
            {
                pd[index] = new PivotDescription(meta.Stub[0].Name, PlacementType.Heading);
                index += 1;
                for (int i = 1, loopTo3 = meta.Stub.Count - 1; i <= loopTo3; i++)
                {
                    pd[index] = new PivotDescription(meta.Stub[i].Name, PlacementType.Stub);
                    index += 1;
                }
            }
            else
            {
                // Heading
                pd[index] = new PivotDescription(meta.Stub[0].Name, PlacementType.Heading);
                index += 1;
                for (int i = 0, loopTo1 = meta.Heading.Count - 2; i <= loopTo1; i++)
                {
                    pd[index] = new PivotDescription(meta.Heading[i].Name, PlacementType.Heading);
                    index += 1;
                }

                // Stub
                for (int i = 1, loopTo2 = meta.Stub.Count - 1; i <= loopTo2; i++)
                {
                    pd[index] = new PivotDescription(meta.Stub[i].Name, PlacementType.Stub);
                    index += 1;
                }
                pd[index] = new PivotDescription(meta.Heading[meta.Heading.Count - 1].Name, PlacementType.Stub);
            }

            var p = new Pivot();

            return p.Execute(mModel, pd);

        }

        public PXModel PivotCCW(PXModel model)
        {

            var meta = model.Meta;
            var pd = new PivotDescription[meta.Variables.Count];
            int index = 0;

            if (meta.Stub.Count == 0)
            {
                pd[index] = new PivotDescription(meta.Heading[0].Name, PlacementType.Stub);
                index += 1;
                for (int i = 1, loopTo = meta.Heading.Count - 1; i <= loopTo; i++)
                {
                    pd[index] = new PivotDescription(meta.Heading[i].Name, PlacementType.Heading);
                    index += 1;
                }
            }
            else if (meta.Heading.Count == 0)
            {
                for (int i = 0, loopTo3 = meta.Stub.Count - 2; i <= loopTo3; i++)
                {
                    pd[index] = new PivotDescription(meta.Stub[i].Name, PlacementType.Stub);
                    index += 1;
                }
                pd[index] = new PivotDescription(meta.Stub[meta.Stub.Count - 1].Name, PlacementType.Heading);
            }
            else
            {
                // Heading
                for (int i = 1, loopTo1 = meta.Heading.Count - 1; i <= loopTo1; i++)
                {
                    pd[index] = new PivotDescription(meta.Heading[i].Name, PlacementType.Heading);
                    index += 1;
                }
                pd[index] = new PivotDescription(meta.Stub[meta.Stub.Count - 1].Name, PlacementType.Heading);
                index += 1;

                // Stub
                pd[index] = new PivotDescription(meta.Heading[0].Name, PlacementType.Stub);
                index += 1;
                for (int i = 0, loopTo2 = meta.Stub.Count - 2; i <= loopTo2; i++)
                {
                    pd[index] = new PivotDescription(meta.Stub[i].Name, PlacementType.Stub);
                    index += 1;
                }
            }


            var p = new Pivot();

            return p.Execute(model, pd);

        }

        // Public Function Sort(ByVal model As PCAxis.Paxiom.PXModel) As PCAxis.Paxiom.PXModel
        // Dim pd(model.Meta.Variables.Count - 1) As PCAxis.Paxiom.Operations.PivotDescription
        // Dim index As Integer = 0

        // For Each var As Variable In model.Meta.Stub
        // pd(index) = New PCAxis.Paxiom.Operations.PivotDescription(var.Name, PlacementType.Heading)
        // index += 1
        // Next
        // For Each var As Variable In model.Meta.Heading
        // pd(index) = New PCAxis.Paxiom.Operations.PivotDescription(var.Name, PlacementType.Heading)
        // index += 1
        // Next
        // Dim p As New PCAxis.Paxiom.Operations.Pivot
        // Return p.Execute(model, pd)
        // End Function

        #endregion

    }

}