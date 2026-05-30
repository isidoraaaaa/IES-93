using CIM.Model;
using FTN.Common;
using FTN.ESI.SIMES.CIM.CIMAdapter.Manager;
using FTN.Project93;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTN.ESI.SIMES.CIM.CIMAdapter.Importer
{
    public class Project93Importer
    {
        private static Project93Importer p93Importer = null;
        private static object singletoneLock = new object();
        private ConcreteModel concreteModel;
        private Delta delta;
        private ImportHelper importHelper;
        private TransformAndLoadReport report;

        public static Project93Importer Instance
        {
            get
            {
                if (p93Importer == null)
                {
                    lock (singletoneLock)
                    {
                        if (p93Importer == null)
                        {
                            p93Importer = new Project93Importer();
                            p93Importer.Reset();
                        }
                    }
                }
                return p93Importer;
            }
        }

        public Delta NMSDelta
        {
            get
            {
                return delta;
            }
        }

        public void Reset()
        {
            concreteModel = null;
            delta = new Delta();
            importHelper = new ImportHelper();
            report = null;
        }
        public TransformAndLoadReport CreateNMSDelta(ConcreteModel cimConcreteModel)
        {
            LogManager.Log("Importing Project93 Elements...", LogLevel.Info);
            report = new TransformAndLoadReport();
            concreteModel = cimConcreteModel;
            delta.ClearDeltaOperations();

            if ((concreteModel != null) && (concreteModel.ModelMap != null))
            {
                try
                {
                    // convert into DMS elements
                    ConvertModelAndPopulateDelta();
                }
                catch (Exception ex)
                {
                    string message = string.Format("{0} - ERROR in data import - {1}", DateTime.Now, ex.Message);
                    LogManager.Log(message);
                    report.Report.AppendLine(ex.Message);
                    report.Success = false;
                }
            }
            LogManager.Log("Importing Project93 Elements - END.", LogLevel.Info);
            return report;
        }

        private void ConvertModelAndPopulateDelta()
        {
            LogManager.Log("Loading elements and creating delta...", LogLevel.Info);

            //// import all concrete model types (DMSType enum)
            ImportTopologicalNodes();
            ImportEquipmentContainers();
            ImportConnectivityNodes();
            ImportSwitches();
            ImportTerminals();
            ImportMeasurements();

            LogManager.Log("Loading elements and creating delta completed.", LogLevel.Info);
        }

        private void ImportTopologicalNodes()
        {
            SortedDictionary<string, object> cimTopologicalNodes = concreteModel.GetAllObjectsOfType("FTN.Project93.TopologicalNode");
            if (cimTopologicalNodes != null)
            {
                foreach (KeyValuePair<string, object> cimTopologicalNodePair in cimTopologicalNodes)
                {
                    FTN.Project93.TopologicalNode cimTopologicalNode = cimTopologicalNodePair.Value as FTN.Project93.TopologicalNode;

                    ResourceDescription rd = CreateTopologicalNodeResourceDescription(cimTopologicalNode);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("TopologicalNode ID = ").Append(cimTopologicalNode.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("TopologicalNode ID = ").Append(cimTopologicalNode.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateTopologicalNodeResourceDescription(FTN.Project93.TopologicalNode cimTopologicalNode)
        {
            ResourceDescription rd = null;
            if (cimTopologicalNode != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.TOPOLOGICALNODE, importHelper.CheckOutIndexForDMSType(DMSType.TOPOLOGICALNODE));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimTopologicalNode.ID, gid);

                ////populate ResourceDescription
                Project93Converter.PopulateTopologicalNodeProperties(cimTopologicalNode, rd);
            }
            return rd;
        }

        private void ImportEquipmentContainers()
        {
            SortedDictionary<string, object> cimEquipmentContainers = concreteModel.GetAllObjectsOfType("FTN.Project93.EquipmentContainer");
            if (cimEquipmentContainers != null)
            {
                foreach (KeyValuePair<string, object> cimEquipmentContainerPair in cimEquipmentContainers)
                {
                    FTN.Project93.EquipmentContainer cimEquipmentContainer = cimEquipmentContainerPair.Value as FTN.Project93.EquipmentContainer;

                    ResourceDescription rd = CreateEquipmentContainerResourceDescription(cimEquipmentContainer);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("EquipmentContainer ID = ").Append(cimEquipmentContainer.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("EquipmentContainer ID = ").Append(cimEquipmentContainer.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateEquipmentContainerResourceDescription(FTN.Project93.EquipmentContainer cimEquipmentContainer)
        {
            ResourceDescription rd = null;
            if (cimEquipmentContainer != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.EQCONTAINER, importHelper.CheckOutIndexForDMSType(DMSType.EQCONTAINER));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimEquipmentContainer.ID, gid);

                ////populate ResourceDescription
                Project93Converter.PopulateEquipmentContainerProperties(cimEquipmentContainer, rd);
            }
            return rd;
        }

        private void ImportConnectivityNodes()
        {
            SortedDictionary<string, object> cimConnectivityNodes = concreteModel.GetAllObjectsOfType("FTN.Project93.ConnectivityNode");
            if (cimConnectivityNodes != null)
            {
                foreach (KeyValuePair<string, object> cimConnectivityNodePair in cimConnectivityNodes)
                {
                    FTN.Project93.ConnectivityNode cimConnectivityNode = cimConnectivityNodePair.Value as FTN.Project93.ConnectivityNode;

                    ResourceDescription rd = CreateConnectivityNodeResourceDescription(cimConnectivityNode);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("ConnectivityNode ID = ").Append(cimConnectivityNode.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("ConnectivityNode ID = ").Append(cimConnectivityNode.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateConnectivityNodeResourceDescription(FTN.Project93.ConnectivityNode cimConnectivityNode)
        {
            ResourceDescription rd = null;
            if (cimConnectivityNode != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.CONNECTIVITYNODE, importHelper.CheckOutIndexForDMSType(DMSType.CONNECTIVITYNODE));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimConnectivityNode.ID, gid);

                ////populate ResourceDescription
                Project93Converter.PopulateConnectivityNodeProperties(cimConnectivityNode, rd, importHelper, report);
            }
            return rd;
        }

        private void ImportSwitches()
        {
            SortedDictionary<string, object> cimSwitches = concreteModel.GetAllObjectsOfType("FTN.Project93.Switch");
            if (cimSwitches != null)
            {
                foreach (KeyValuePair<string, object> cimSwitchPair in cimSwitches)
                {
                    FTN.Project93.Switch cimSwitch = cimSwitchPair.Value as FTN.Project93.Switch;

                    ResourceDescription rd = CreateSwitchResourceDescription(cimSwitch);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("Switch ID = ").Append(cimSwitch.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("Switch ID = ").Append(cimSwitch.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateSwitchResourceDescription(FTN.Project93.Switch cimSwitch)
        {
            ResourceDescription rd = null;
            if (cimSwitch != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.SWITCH, importHelper.CheckOutIndexForDMSType(DMSType.SWITCH));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimSwitch.ID, gid);

                ////populate ResourceDescription
                Project93Converter.PopulateSwitchProperties(cimSwitch, rd, importHelper, report);
            }
            return rd;
        }

        private void ImportTerminals()
        {
            SortedDictionary<string, object> cimTerminals = concreteModel.GetAllObjectsOfType("FTN.Project93.Terminal");
            if (cimTerminals != null)
            {
                foreach (KeyValuePair<string, object> cimTerminalPair in cimTerminals)
                {
                    FTN.Project93.Terminal cimTerminal = cimTerminalPair.Value as FTN.Project93.Terminal;

                    ResourceDescription rd = CreateTerminalResourceDescription(cimTerminal);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("Terminal ID = ").Append(cimTerminal.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("Terminal ID = ").Append(cimTerminal.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }

        private ResourceDescription CreateTerminalResourceDescription(FTN.Project93.Terminal cimTerminal)
        {
            ResourceDescription rd = null;
            if (cimTerminal != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.TERMINAL, importHelper.CheckOutIndexForDMSType(DMSType.TERMINAL));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimTerminal.ID, gid);

                ////populate ResourceDescription
                Project93Converter.PopulateTerminalProperties(cimTerminal, rd, importHelper, report);
            }
            return rd;
        }

        private void ImportMeasurements()
        {
            SortedDictionary<string, object> cimMeasurements = concreteModel.GetAllObjectsOfType("FTN.Project93.Measurement");
            if (cimMeasurements != null)
            {
                foreach (KeyValuePair<string, object> cimMeasurementsPair in cimMeasurements)
                {
                    FTN.Project93.Measurement cimMeasurement = cimMeasurementsPair.Value as FTN.Project93.Measurement;

                    ResourceDescription rd = CreateMeasurementResourceDescription(cimMeasurement);
                    if (rd != null)
                    {
                        delta.AddDeltaOperation(DeltaOpType.Insert, rd, true);
                        report.Report.Append("Measurement ID = ").Append(cimMeasurement.ID).Append(" SUCCESSFULLY converted to GID = ").AppendLine(rd.Id.ToString());
                    }
                    else
                    {
                        report.Report.Append("Measurement ID = ").Append(cimMeasurement.ID).AppendLine(" FAILED to be converted");
                    }
                }
                report.Report.AppendLine();
            }
        }


        private ResourceDescription CreateMeasurementResourceDescription(FTN.Project93.Measurement cimMeasurement)
        {
            ResourceDescription rd = null;
            if (cimMeasurement != null)
            {
                long gid = ModelCodeHelper.CreateGlobalId(0, (short)DMSType.MEASUREMENT, importHelper.CheckOutIndexForDMSType(DMSType.MEASUREMENT));
                rd = new ResourceDescription(gid);
                importHelper.DefineIDMapping(cimMeasurement.ID, gid);

                ////populate ResourceDescription
                Project93Converter.PopulateMeasurementProperties(cimMeasurement, rd, importHelper, report);
            }
            return rd;
        }
    }


}
