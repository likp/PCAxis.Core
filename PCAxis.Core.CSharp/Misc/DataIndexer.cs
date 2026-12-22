using System;

namespace PCAxis.Paxiom
{

    public class DataIndexer
    {

        private int[] _pmStub;
        private int[] _pmHeading;
        private int[] _weightHeading;
        private int[] _weightStub;
        private PXMeta _meta;


        public int[] StubIndecies
        {
            get
            {
                return _weightStub;
            }
        }

        public int[] HeadingIndecies
        {
            get
            {
                return _weightHeading;
            }
        }

        public DataIndexer(PXMeta meta)
        {
            _meta = meta;
            if (meta.Heading.Count == 0)
            {
                _weightHeading = null;
            }
            else
            {
                _weightHeading = new int[meta.Heading.Count];
            }
            if (meta.Stub.Count == 0)
            {
                _weightStub = null;
            }
            else
            {
                _weightStub = new int[meta.Stub.Count];
            }
            _pmStub = CreatePMatrix(meta.Stub);
            _pmHeading = CreatePMatrix(meta.Heading);
        }


        public void SetContext(int rowIndex, int columnIndex)
        {
            CalcHeadingWeights(columnIndex, _meta.Heading);
            CalcStubWeights(rowIndex, _meta.Stub);
        }

        private int[] CreatePMatrix(Variables variables)
        {
            int size = variables.Count;

            int[] pMatrix;
            // Check that there is at least one variable in the Heading
            if (size > 0)
            {
                pMatrix = new int[size + 1];

                for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                {
                    pMatrix[index] = 1;
                    for (int j = index, loopTo1 = size - 1; j <= loopTo1; j++)
                        pMatrix[index] *= variables[j].Values.Count;
                }
                pMatrix[size] = 1;
            }
            else
            {
                pMatrix = null;
            }

            return pMatrix;
        }

        private void CalcHeadingWeights(int columnIndex, Variables headingVariables)
        {
            if (_weightHeading is null)
            {
                return;
            }

            int size = _weightHeading.Length;

            for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                _weightHeading[index] = Convert.ToInt32(Math.Floor(columnIndex / (double)_pmHeading[index + 1])) % headingVariables[index].Values.Count;
        }

        private void CalcStubWeights(int rowIndex, Variables stubVariables)
        {
            if (_weightStub is null)
            {
                return;
            }

            int size = _weightStub.Length;

            for (int index = 0, loopTo = size - 1; index <= loopTo; index++)
                _weightStub[index] = Convert.ToInt32(Math.Floor(rowIndex / (double)_pmStub[index + 1])) % stubVariables[index].Values.Count;
        }

    }

}