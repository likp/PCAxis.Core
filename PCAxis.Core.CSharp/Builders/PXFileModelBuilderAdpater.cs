using System;
using System.Collections;
using System.Collections.Generic;
using PCAxis.Paxiom.Extensions;

namespace PCAxis.Paxiom
{
    /// <summary>
    /// Adapter for IPXModelBuilder suitable for file based storages
    /// </summary>
    /// <remarks></remarks>
    public class PXFileModelBuilderAdpater : PXModelBuilderAdapter, IDisposable
    {

        private static log4net.ILog Logger = log4net.LogManager.GetLogger(typeof(PXFileModelBuilderAdpater));

        // The "cursor" position i the entire data matrixx including the unselected data
        protected int m_dataIndex;
        protected int m_selectedRowLength;
        protected int m_selectedColumnLength;

        // The real number of columns in the entire data matrix includes unselected data
        protected int m_dataColumnLength;
        // The real number of rows in the entire data matrix includes unselected data
        protected int m_dataRowLength;
        // The current row that the writer "cursor" is
        protected int m_currentRow;
        // The current column that the writer "cursor" is
        protected int m_currentColumn;
        protected bool m_useFile;

        protected int[] m_pickleMatrixHeading;
        protected int[] m_pickleMatrixStub;



        protected bool m_hasReadMeta = false;
        protected bool m_hasReadData = false;


        protected BitArray[] m_selectionHeading;
        protected BitArray[] m_selectionStub;

        protected List<Operations.EliminationDescription> m_eliminations = new List<Operations.EliminationDescription>();


        protected override void BeginBuildForSelection()
        {
            m_builderState = ModelBuilderStateType.BuildingForSelection;
            base.BeginBuildForSelection();
            // Will only BuildMeta once data once
            if (m_hasReadMeta)
            {
                Logger.Debug("Metadata already read");
                // TODO FIX Error code
                // Throw New PCAxis.Paxiom.PXModelParserException("Already read meta", "")
            }
        }

        protected override void EndBuildForSelection()
        {
            m_hasReadMeta = true;
            base.EndBuildForSelection();
            m_builderState = ModelBuilderStateType.BuildForSelection;
        }



        public override bool BuildForPresentation(Selection[] selection)
        {
            m_builderState = ModelBuilderStateType.BuildingForPresentation;
            // Can only be called once
            if (m_hasReadData)
            {
                Logger.Warn("Data already read");
                // TODO FIX Error code
                throw new PXModelParserException("Already read data", "");
            }

            // Must read the meta data prior
            if (!m_hasReadMeta)
            {
                BuildForSelection();
            }

            InitDataHandler(selection);

            // Set the size of the data matrix
            m_model.Data.SetMatrixSize(m_selectedRowLength, m_selectedColumnLength);
            try
            {
                m_parser.ParseData(DataHandler, m_model.Meta.GetRowLength()); // RowLength)
            }
            catch (Exception ex)
            {
                Errors.Add(new BuilderMessage(ex.Message));
            }

            PruneMeta();

            m_model.Meta.CreateTitle();
            m_model.IsComplete = true;
            m_hasReadData = true;

            if (Errors.Count > 0)
            {
                Logger.WarnFormat("Fatal error when building for presentation");
                return false;
            }

            m_builderState = ModelBuilderStateType.BuildForPresentation;

            if (m_parser is not null && typeof(IDisposable).IsAssignableFrom(m_parser.GetType()))
            {
                ((IDisposable)m_parser).Dispose();
            }

            return true;

        }


        /// <summary>
        /// Initialize the reading of the data
        /// </summary>
        /// <remarks></remarks>
        protected void InitDataHandler(Selection[] selection)
        {
            InitPickleMatrix();

            m_selectionHeading = new BitArray[m_model.Meta.Heading.Count];
            for (int i = 0, loopTo = m_selectionHeading.Length - 1; i <= loopTo; i++)
                m_selectionHeading[i] = new BitArray(m_model.Meta.Heading[i].Values.Count, false);

            m_selectionStub = new BitArray[m_model.Meta.Stub.Count];
            for (int i = 0, loopTo1 = m_selectionStub.Length - 1; i <= loopTo1; i++)
                m_selectionStub[i] = new BitArray(m_model.Meta.Stub[i].Values.Count, false);

            m_selectedRowLength = 1;
            m_selectedColumnLength = 1;

            Variable v;
            Selection s;
            BitArray sv;

            for (int i = 0, loopTo2 = selection.Length - 1; i <= loopTo2; i++)
            {
                s = selection[i];
                v = m_model.Meta.Variables.GetByCode(s.VariableCode);

                // Handles eliminations
                if (s.ValueCodes.Count == 0 & v.Elimination)
                {
                    if (v.EliminationValue is null)
                    {
                        // TODO SUM ALL
                        for (int j = 0, loopTo3 = v.Values.Count - 1; j <= loopTo3; j++)
                            s.ValueCodes.Add(v.Values[j].Code);

                        m_eliminations.Add(new Operations.EliminationDescription(v.Code, false));
                    }
                    else
                    {

                        ValueType value;
                        value = FindValue(v, v.EliminationValue.ValueString);
                        s.ValueCodes.Add(value.Code);
                        m_eliminations.Add(new Operations.EliminationDescription(v.Code, true));


                    }
                }

                if (v.Placement == PlacementType.Heading)
                {
                    m_selectedColumnLength *= s.ValueCodes.Count;
                    sv = m_selectionHeading[m_model.Meta.Heading.IndexOf(v)];
                }
                else
                {
                    m_selectedRowLength *= s.ValueCodes.Count;
                    sv = m_selectionStub[m_model.Meta.Stub.IndexOf(v)];
                }

                int cIndex;
                for (int j = 0, loopTo4 = v.Values.Count - 1; j <= loopTo4; j++)
                {
                    cIndex = s.ValueCodes.IndexOf(v.Values[j].Code);
                    if (cIndex > -1)
                    {
                        sv[j] = true;
                        s.ValueCodes.RemoveAt(cIndex);
                    }
                    if (s.ValueCodes.Count == 0)
                    {
                        break;
                    }
                }
            }

            m_currentColumn = 0;
            m_currentRow = 0;
            m_dataIndex = 0;
            m_dataColumnLength = 1;
            foreach (Variable @var in m_model.Meta.Heading)
                m_dataColumnLength *= @var.Values.Count;
            m_dataRowLength = 1;
            foreach (Variable @var in m_model.Meta.Stub)
                m_dataRowLength *= @var.Values.Count;

        }

        /// <summary>
        /// Removes unnecessary data that is no longer applicable on the cube.
        /// </summary>
        /// <remarks></remarks>
        public virtual void PruneMeta()
        {
            bool valRemoved;

            // Removes unselected values in the Stub
            for (int i = 0, loopTo = m_model.Meta.Stub.Count - 1; i <= loopTo; i++)
            {
                valRemoved = false;
                var v = m_model.Meta.Stub[i];
                var s = m_selectionStub[i];
                for (int j = s.Count - 1; j >= 0; j -= 1)
                {
                    if (!s[j])
                    {
                        v.Values.RemoveAt(j);
                        valRemoved = true;
                    }
                }

                if (valRemoved)
                {
                    UpdateElimination(v);
                    RemoveHierarchies(v);
                }
            }
            // Removes unselected values in the Heading
            for (int i = 0, loopTo1 = m_model.Meta.Heading.Count - 1; i <= loopTo1; i++)
            {
                valRemoved = false;
                var v = m_model.Meta.Heading[i];
                var s = m_selectionHeading[i];
                for (int j = s.Count - 1; j >= 0; j -= 1)
                {
                    if (!s[j])
                    {
                        v.Values.RemoveAt(j);
                        valRemoved = true;
                    }
                }

                if (valRemoved)
                {
                    UpdateElimination(v);
                    RemoveHierarchies(v);
                }
            }

            // Timevalues
            foreach (Variable variable in m_model.Meta.Variables)
            {
                if (variable.HasTimeValue)
                {
                    variable.BuildTimeValuesString();
                }
            }

            // Removes eliminated variables
            if (m_eliminations.Count > 0)
            {
                var func = new Operations.Elimination();
                m_model = func.Execute(m_model, m_eliminations.ToArray());
            }


            // TODO Petros Prio A prune Notes and other stuff.

            m_model.Meta.Prune();
            // This functionality was moved to PXMeta.PruneMeta
            // Loop CellNotes and verify their existance
            // Dim checkVar As Variable
            // Dim doRemove As Boolean
            // For j As Integer = _model.Meta.CellNotes.Count - 1 To 0 Step -1
            // doRemove = False
            // For i As Integer = _model.Meta.CellNotes(j).Conditions.Count - 1 To 0 Step -1
            // ' Check the variable for existance
            // checkVar = _model.Meta.Variables.GetByCode(_model.Meta.CellNotes(j).Conditions(i).VariableCode)
            // ' Check the variable
            // If checkVar Is Nothing Then
            // doRemove = True
            // Exit For
            // Else
            // ' Check the value
            // If checkVar.Values.GetByCode(_model.Meta.CellNotes(j).Conditions(i).ValueCode) Is Nothing Then
            // doRemove = True
            // Exit For
            // End If
            // End If
            // Next
            // If doRemove Then
            // _model.Meta.CellNotes.RemoveAt(j)
            // End If
            // Next
            // ' Now do the same for datanotecells
            // For j As Integer = _model.Meta.DataNoteCells.Count - 1 To 0 Step -1
            // doRemove = False
            // For i As Integer = _model.Meta.DataNoteCells(j).Conditions.Count - 1 To 0 Step -1
            // ' Check the variable for existance
            // checkVar = _model.Meta.Variables.GetByCode(_model.Meta.DataNoteCells(j).Conditions(i).VariableCode)
            // ' Check the variable
            // If checkVar Is Nothing Then
            // doRemove = True
            // Exit For
            // Else
            // ' Check the value
            // If checkVar.Values.GetByCode(_model.Meta.DataNoteCells(j).Conditions(i).ValueCode) Is Nothing Then
            // doRemove = True
            // Exit For
            // End If
            // End If
            // Next

            // If doRemove Then
            // _model.Meta.DataNoteCells.RemoveAt(j)
            // End If
            // Next

        }

        /// <summary>
        /// Called AFTER one or more values are REMOVED from a variable to remove the hierarchies for that variable.
        /// All values must be selected for a variable for hiearchies to exist.
        /// </summary>
        /// <param name="variable">The variable</param>
        /// <remarks></remarks>
        private void RemoveHierarchies(Variable variable)
        {
            if (variable.Hierarchy.IsHierarchy)
            {
                variable.Hierarchy.Clear();
            }
        }

        /// <summary>
        /// Called AFTER one or more values are REMOVED from a variable to update the elimination of that variable
        /// </summary>
        /// <param name="variable">The variable to update</param>
        /// <remarks></remarks>
        private void UpdateElimination(Variable variable)
        {
            if (variable.EliminationValue is null)
            {
                // If no EliminationValue exists all values must be selected
                variable.Elimination = false;
            }
            else if (variable.Values.GetByCode(variable.EliminationValue.Code) is null)
            {
                // If EliminationValue exists that value must be selected
                variable.Elimination = false;
                variable.EliminationValue = null;
            }

        }

        private void DataHandler(double[] data, int startIndex, int stopIndex, ref bool stopReading)
        {
            double d;
            double[] buffer; // Promote to member
            int writeIndex = 0;

            buffer = new double[stopIndex - startIndex + 1];

            for (int i = startIndex, loopTo = stopIndex; i <= loopTo; i++)
            {
                d = data[i];
                if (!CancelData())
                {
                    m_currentColumn += 1;
                    buffer[writeIndex] = d;
                    writeIndex += 1;
                    if (m_currentColumn == m_selectedColumnLength)
                    {
                        m_currentColumn = 0;
                        m_currentRow += 1;
                    }

                }
                m_dataIndex += 1;
            }

            if (writeIndex > 0)
            {
                m_model.Data.Write(buffer, 0, writeIndex - 1);
            }

            if (m_model.Data.IsMatrixLoaded)
            {
                stopReading = true;
            }
            else
            {
                stopReading = false;
            }
        }


        #region Data reading

        /// <summary>
        /// Calculates help matrixes for TODO
        /// </summary>
        /// <remarks>If there is no variable in the stub or heding there corsponding matrix will be set to Nothing/null</remarks>
        private void InitPickleMatrix()
        {
            int size = m_model.Meta.Heading.Count;

            // Check that there is at least one variable in the Heading
            if (size > 0)
            {
                // _pickleMatrixHeading = New Integer(size - 1) {}
                m_pickleMatrixHeading = new int[size + 1];

                for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                {
                    m_pickleMatrixHeading[index] = 1;
                    for (int j = index, loopTo1 = size - 1; j <= loopTo1; j++)
                        m_pickleMatrixHeading[index] *= m_model.Meta.Heading[j].Values.Count;
                    m_pickleMatrixHeading[size] = 1;
                }
            }
            else
            {
                m_pickleMatrixHeading = null;
            }

            size = m_model.Meta.Stub.Count;
            // Check that there is at least one variable in the Stub
            if (size > 0)
            {
                // _pickleMatrixStub = New Integer(size - 1) {}
                m_pickleMatrixStub = new int[size + 1];

                for (int index = 0, loopTo2 = size - 1; index <= loopTo2; index++)
                {
                    m_pickleMatrixStub[index] = 1;
                    for (int j = index, loopTo3 = size - 1; j <= loopTo3; j++)
                        m_pickleMatrixStub[index] *= m_model.Meta.Stub[j].Values.Count;
                }
                m_pickleMatrixStub[size] = 1;
            }
            else
            {
                m_pickleMatrixStub = null;
            }

        }

        /// <summary>
        /// Checks if all selected data has been read.
        /// </summary>
        /// <returns>Returns True if all selected data has been read otherwise False</returns>
        /// <remarks></remarks>
        private bool CancelData()
        {
            int size;
            size = m_model.Meta.Heading.Count;

            for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
            {
                if (!(index == size - 1))
                {
                    if (!m_selectionHeading[index][Convert.ToInt32(Math.Floor(m_dataIndex % m_pickleMatrixHeading[index] / (double)m_pickleMatrixHeading[index + 1]))])
                    {
                        return true;
                    }
                }
                else if (!m_selectionHeading[index][Convert.ToInt32(Math.Floor((decimal)(m_dataIndex % m_pickleMatrixHeading[index])))])
                {
                    return true;
                }
            }

            size = m_model.Meta.Stub.Count;

            for (int index = 0, loopTo1 = size - 1; index <= loopTo1; index++)
            {
                if (index == 0)
                {
                    // If size > 1 Then
                    if (!m_selectionStub[index][Convert.ToInt32(Math.Floor(m_dataIndex / (double)(m_dataColumnLength * m_pickleMatrixStub[index + 1])))])
                    {
                        return true;
                    }
                }
                // End If

                else if (index == size - 1)
                {
                    if (!m_selectionStub[index][Convert.ToInt32(Math.Floor(m_dataIndex / (double)m_dataColumnLength)) % m_pickleMatrixStub[index]])
                    {
                        return true;
                    }
                }
                else if (!m_selectionStub[index][Convert.ToInt32(Math.Floor(m_dataIndex / (double)(m_dataColumnLength * m_pickleMatrixStub[index + 1]))) % m_model.Meta.Stub[index].Values.Count])
                {
                    return true;
                }
            }
            return false;
        }


        #endregion


        /// <summary>
        /// Finds variables by there names
        /// </summary>
        /// <param name="meta">the meta data where to find the variable</param>
        /// <param name="findId">the search string</param>
        /// <returns>The variable with findId as name</returns>
        /// <remarks></remarks>
        protected override Variable FindVariable(PXMeta meta, string findId)
        {
            Variable variable = null;

            if (findId.Equals(PXConstant.SORTVARIABLE))
            {
                // Sortvariable - Get name from languagemanager
                findId = m_model.Meta.GetLocalizedSortVariableName(m_selectedLanguage);
            }

            variable = meta.Variables.GetByName(findId, meta.CurrentLanguageIndex);

            if (variable is null)
            {
                if (m_model.Meta.Variables.Count == 0)
                {
                    // Throw New PXModelParserException(GetLocalizedString(ErrorCodes.STUB_AND_HEADING_MISSING))
                    throw new PXModelParserException(ErrorCodes.STUB_AND_HEADING_MISSING);
                }
            }

            return variable;
        }

        /// <summary>
        /// Finds variables by there names and for a given language
        /// </summary>
        /// <param name="meta">the meta data where to find the variable</param>
        /// <param name="findId">the search string</param>
        /// <param name="lang">the language index to look for</param>
        /// <returns>The variable with findId as name</returns>
        /// <remarks></remarks>
        protected override Variable FindVariable(PXMeta meta, string findId, int lang)
        {
            Variable variable = null;

            if (findId.Equals(PXConstant.SORTVARIABLE))
            {
                // Sortvariable - Get name from languagemanager
                findId = m_model.Meta.GetLocalizedSortVariableName(m_selectedLanguage);
            }

            variable = meta.Variables.GetByName(findId, meta.CurrentLanguageIndex);

            if (variable is null)
            {
                if (m_model.Meta.Variables.Count == 0)
                {
                    throw new PXModelParserException(this.GetLocalizedString(ErrorCodes.STUB_AND_HEADING_MISSING));
                }
            }

            return variable;
        }

        /// <summary>
        /// Finds a value in the variables value collection by matching the name
        /// </summary>
        /// <param name="variable">the variable containening the value</param>
        /// <param name="findId">the name of the value</param>
        /// <returns>The value having findId as it's Value property</returns>
        /// <remarks></remarks>
        protected override ValueType FindValue(Variable variable, string findId)
        {
            return variable.Values.GetByName(findId);
        }

        private bool disposedValue = false;        // To detect redundant calls

        // IDisposable
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {

                    if (m_parser is not null && typeof(IDisposable).IsAssignableFrom(m_parser.GetType()))
                    {
                        ((IDisposable)m_parser).Dispose();
                    }

                }

                // TODO: free your own state (unmanaged objects).
                // TODO: set large fields to null.
            }
            disposedValue = true;
        }

        #region  IDisposable Support 
        // This code added by Visual Basic to correctly implement the disposable pattern.
        public void Dispose()
        {
            // Do not change this code.  Put cleanup code in Dispose(ByVal disposing As Boolean) above.
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion

        ~PXFileModelBuilderAdpater()
        {
        }
    }

}