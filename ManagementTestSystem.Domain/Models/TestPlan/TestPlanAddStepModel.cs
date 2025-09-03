using ManagementTestSystem.Domain.Entities.Base;
using ManagementTestSystem.Domain.Enums;
using ManagementTestSystem.Domain.Models.Instrument;
using System;
using System.Collections.Generic;

namespace ManagementTestSystem.Domain.Models.TestPlan
{
    public class TestPlanAddStepModel
    {
        public Guid? IdInstrument { get; set; }
        public Guid? IdInstrumentCommand { get; set; }
        public BasicFlowEnum TypeStep { get; set; }
        public string Name {  get; set; }
        public decimal Order { get; set; }
        public string Description { get; set; }
        public List<InstrumentModel> Instruments { get; set; } 
        public InstrumentCommandBase CommandParent { get; set; }
        public decimal OrderParent { get; set; } = -1;
        public ConditionalTestPlanResponseEnum? DialogResponse { get; set; }
        public string DialogTitle { get; set; }
        public string DialogMessage { get; set; }
        public IfYesOkEnum? IfYesOkDialog { get; set; }
        public IfNoCancelEnum? IfNoCancelDialog { get; set; }
        public int? ConditionalStepOrder { get; set; }
        public string ConditionalStepDescription { get; set; }
        public Guid? IdConditionalCommand { get; set; }
        public InstrumentCommandBase? ConditionalCommand { get; set; }
        public Guid? IdCommand { get; set; }
        public InstrumentCommandBase? Command { get; set; }
        public ConditionalTypeResponseEnum? ConditionalTypeResponse { get; set; }
        public ConditionalComparator? Conditional {  get; set; }
        public string ConditionalResponse {  get; set; }
        public TestPlanAddStepConditionalBase DataTrue { get; set; }
        public TestPlanAddStepConditionalBase DataFalse { get; set; }
        public string Result {  get; set; }
        public decimal Delay { get; set; }
        public decimal Timeout { get; set; }
        public List<TestPlanAddStepSettingsConditionalIFModel>? ConditionalsIF {  get; set; }
        public bool IsUpdate { get; set; }
        public ConditionalEqualsEnum? ConditionalEqualsEnum { get; set; }
        public ConditionalThenEnum? ConditionalThenEnum { get; set; }
        public string CommandText { get; set; }

    }
}
