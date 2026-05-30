using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using FTN.Common;
using FTN.Services.NetworkModelService.DataModel.Wires;

namespace FTN.Services.NetworkModelService.DataModel.Core
{
	public class Equipment : PowerSystemResource
	{		
		private bool isUnderground;
		private bool isPrivate;
		private bool aggregate;
		private bool normallyInService;
		private long equipmentContainer = 0;
						
		public Equipment(long globalId) : base(globalId) 
		{
		}
	
		public bool IsUnderground
		{
			get
			{
				return isUnderground;
			}

			set
			{
				isUnderground = value;
			}
		}

		public bool IsPrivate
		{
			get 
			{
				return isPrivate; 
			}
			
			set
			{ 
				isPrivate = value; 
			}
		}

        public bool Aggregate
        {
            get
            {
                return aggregate;
            }

            set
            {
                aggregate = value;
            }
        }
        public bool NormallyInService
        {
            get
            {
                return normallyInService;
            }

            set
            {
                normallyInService = value;
            }
        }

        public long EquipmentContainer
        {
            get
            {
                return equipmentContainer;
            }

            set
            {
                equipmentContainer = value;
            }
        }

        public override bool Equals(object obj)
		{
			if (base.Equals(obj))
			{
				Equipment x = (Equipment)obj;
				return ((x.isUnderground == this.isUnderground) &&
						(x.isPrivate == this.isPrivate) &&
						 x.aggregate == this.aggregate &&
						 x.normallyInService == this.NormallyInService &&
						 x.EquipmentContainer == this.EquipmentContainer);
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

		#region IAccess implementation

		public override bool HasProperty(ModelCode property)
		{
			switch (property)
			{
				case ModelCode.EQUIPMENT_ISUNDERGROUND:
				case ModelCode.EQUIPMENT_ISPRIVATE:
                case ModelCode.EQUIPMENT_AGGREGATE:
                case ModelCode.EQUIPMENT_NORMALLYINSERVICE:
                case ModelCode.EQUIPMENT_EQCONTAINER:

                    return true;
				default:
					return base.HasProperty(property);
			}
		}

		public override void GetProperty(Property property)
		{
			switch (property.Id)
			{
				case ModelCode.EQUIPMENT_ISUNDERGROUND:
					property.SetValue(isUnderground);
					break;

				case ModelCode.EQUIPMENT_ISPRIVATE:
					property.SetValue(isPrivate);
					break;
                case ModelCode.EQUIPMENT_AGGREGATE:
                    property.SetValue(aggregate);
                    break;

                case ModelCode.EQUIPMENT_NORMALLYINSERVICE:
                    property.SetValue(normallyInService);
                    break;
                case ModelCode.EQUIPMENT_EQCONTAINER:
                    property.SetValue(equipmentContainer);
                    break;

                default:
					base.GetProperty(property);
					break;
			}
		}

		public override void SetProperty(Property property)
		{
			switch (property.Id)
			{
				case ModelCode.EQUIPMENT_ISUNDERGROUND:
					isUnderground = property.AsBool();
					break;

				case ModelCode.EQUIPMENT_ISPRIVATE:
					isPrivate = property.AsBool();
					break;


				case ModelCode.EQUIPMENT_AGGREGATE:
					aggregate = property.AsBool();
					break;


				case ModelCode.EQUIPMENT_NORMALLYINSERVICE:
					normallyInService = property.AsBool();
					break;


				case ModelCode.EQUIPMENT_EQCONTAINER:
					equipmentContainer = property.AsReference();
					break;
				default:
					base.SetProperty(property);
					break;
			}
		}
        #endregion IAccess implementation


        public override void GetReferences(Dictionary<ModelCode, List<long>> references, TypeOfReference refType)
        {
            if (equipmentContainer != 0 && (refType == TypeOfReference.Reference || refType == TypeOfReference.Both))
            {
                references[ModelCode.EQUIPMENT_EQCONTAINER] = new List<long>();
                references[ModelCode.EQUIPMENT_EQCONTAINER].Add(equipmentContainer);
            }

            base.GetReferences(references, refType);
        }
    }
}
