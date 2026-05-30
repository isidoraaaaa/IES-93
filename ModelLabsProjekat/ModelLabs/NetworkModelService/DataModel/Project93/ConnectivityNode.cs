using FTN.Common;
using FTN.Services.NetworkModelService.DataModel.Core;
using FTN.Services.NetworkModelService.DataModel.Wires;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FTN.Services.NetworkModelService.DataModel.Project93
{
    public class ConnectivityNode : IdentifiedObject
    {
        private long topologicalNode = 0;
        private long connectivityNodeContainer = 0;
        private List<long> terminals = new List<long>();
        public ConnectivityNode(long globalId) : base(globalId)
        {

        }

        public long TopologicalNode
        {
            get
            {
                return topologicalNode;
            }

            set
            {
                topologicalNode = value;
            }
        }

        public long ConnectivityNodeContainer
        {
            get
            {
                return connectivityNodeContainer;
            }

            set
            {
                connectivityNodeContainer = value;
            }
        }

        public List<long> Terminals
        {
            get
            {
                return terminals;
            }

            set
            {
                terminals = value;
            }
        }

        public override bool Equals(object obj)
        {
            if (base.Equals(obj))
            {
                ConnectivityNode x = (ConnectivityNode)obj;
                return (x.topologicalNode== this.topologicalNode && 
                        x.connectivityNodeContainer == this.connectivityNodeContainer && 
                        CompareHelper.CompareLists(x.terminals, this.terminals));
            }
            else
            {
                return false;
            }
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override bool HasProperty(ModelCode t)
        {
            switch (t)
            {
                case ModelCode.CONNECTIVITYNODE_TOPOLOGICALNODE:
                    return true;
                case ModelCode.CONNECTIVITYNODE_CONNODECONTAINER:
                    return true;
                case ModelCode.CONNECTIVITYNODE_TERMINALS:
                    return true;

                default:
                    return base.HasProperty(t);
            }
        }

        public override void GetProperty(Property prop)
        {
            switch (prop.Id)
            {
                case ModelCode.CONNECTIVITYNODE_TOPOLOGICALNODE:
                    prop.SetValue(topologicalNode);
                    break;
                case ModelCode.CONNECTIVITYNODE_CONNODECONTAINER:
                    prop.SetValue(connectivityNodeContainer);
                    break;
                case ModelCode.CONNECTIVITYNODE_TERMINALS:
                    prop.SetValue(terminals);
                    break;
                default:
                    base.GetProperty(prop);
                    break;
            }
        }

        public override void SetProperty(Property property)
        {
            switch (property.Id)
            {
                case ModelCode.CONNECTIVITYNODE_TOPOLOGICALNODE:
                    topologicalNode = property.AsReference();
                    break;

                case ModelCode.CONNECTIVITYNODE_CONNODECONTAINER:
                    connectivityNodeContainer = property.AsReference();
                    break;

                default:
                    base.SetProperty(property);
                    break;
            }
            
        }

        public override bool IsReferenced
        {
            get
            {
                return terminals.Count != 0 || base.IsReferenced;
            }
        }

        public override void GetReferences(Dictionary<ModelCode, List<long>> references, TypeOfReference refType)
        {

            if (topologicalNode != 0 && (refType == TypeOfReference.Reference || refType == TypeOfReference.Both))
            {
                references[ModelCode.CONNECTIVITYNODE_TOPOLOGICALNODE] = new List<long>();
                references[ModelCode.CONNECTIVITYNODE_TOPOLOGICALNODE].Add(topologicalNode);
            }

            if (connectivityNodeContainer != 0 && (refType == TypeOfReference.Reference || refType == TypeOfReference.Both))
            {
                references[ModelCode.CONNECTIVITYNODE_CONNODECONTAINER] = new List<long>();
                references[ModelCode.CONNECTIVITYNODE_CONNODECONTAINER].Add(connectivityNodeContainer);
            }

            if (terminals != null && terminals.Count != 0 && (refType == TypeOfReference.Target || refType == TypeOfReference.Both))
            {
                references[ModelCode.CONNECTIVITYNODE_TERMINALS] = terminals.GetRange(0, terminals.Count);
            }

            base.GetReferences(references, refType);
        }

        public override void AddReference(ModelCode referenceId, long globalId)
        {
            switch (referenceId)
            {
                case ModelCode.TERMINAL_CONNECTIVITYNODE:
                    terminals.Add(globalId);
                    break;

                default:
                    base.AddReference(referenceId, globalId);
                    break;
            }
        }

        public override void RemoveReference(ModelCode referenceId, long globalId)
        {
            switch (referenceId)
            {
                case ModelCode.TERMINAL_CONNECTIVITYNODE:

                    if (terminals.Contains(globalId))
                    {
                        terminals.Remove(globalId);
                    }
                    else
                    {
                        CommonTrace.WriteTrace(CommonTrace.TraceWarning, "Entity (GID = 0x{0:x16}) doesn't contain reference 0x{1:x16}.", this.GlobalId, globalId);
                    }

                    break;

                default:
                    base.RemoveReference(referenceId, globalId);
                    break;
            }
        }
    }
}
