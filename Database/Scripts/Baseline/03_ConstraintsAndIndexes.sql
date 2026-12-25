-- Motora indexes, default constraints, foreign keys, and check constraints
-- Source: SSMS schema export of the Motora database.
-- Run after 02_Tables.sql.

USE [Motora];
GO

SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO

/****** Object:  Index [IX_Appointments_CustomerId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_Appointments_CustomerId] ON [dbo].[Appointments]
(
	[CustomerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Appointments_VehicleId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_Appointments_VehicleId] ON [dbo].[Appointments]
(
	[VehicleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_PartBrands_Name_Active]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_PartBrands_Name_Active] ON [dbo].[PartBrands]
(
	[Name] ASC
)
WHERE ([IsActive]=(1))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_PartCategories_Name_Active]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_PartCategories_Name_Active] ON [dbo].[PartCategories]
(
	[Name] ASC
)
WHERE ([IsActive]=(1))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RefreshTokens_UserId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_RefreshTokens_UserId] ON [dbo].[RefreshTokens]
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RepairOrderAmendmentParts_AmendmentId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_RepairOrderAmendmentParts_AmendmentId] ON [dbo].[RepairOrderAmendmentParts]
(
	[AmendmentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RepairOrderAmendments_RepairOrderId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_RepairOrderAmendments_RepairOrderId] ON [dbo].[RepairOrderAmendments]
(
	[RepairOrderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_AmendmentAdditionalHoursRequests_Assignment]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_AmendmentAdditionalHoursRequests_Assignment] ON [dbo].[RepairOrderAmendmentServiceEmployeeAdditionalHours]
(
	[RepairOrderAmendmentServiceEmployeeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_RepairOrderAmendmentServiceEmployees_Service_Employee]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_RepairOrderAmendmentServiceEmployees_Service_Employee] ON [dbo].[RepairOrderAmendmentServiceEmployees]
(
	[RepairOrderAmendmentServiceId] ASC,
	[EmployeeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_RepairOrderAmendmentServiceEmployeeWorkSessions_Active]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_RepairOrderAmendmentServiceEmployeeWorkSessions_Active] ON [dbo].[RepairOrderAmendmentServiceEmployeeWorkSessions]
(
	[RepairOrderAmendmentServiceEmployeeId] ASC
)
WHERE ([EndedAt] IS NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RepairOrderAmendmentServices_AmendmentId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_RepairOrderAmendmentServices_AmendmentId] ON [dbo].[RepairOrderAmendmentServices]
(
	[AmendmentId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RepairOrderEmployeeEarningDetails_EarningId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_RepairOrderEmployeeEarningDetails_EarningId] ON [dbo].[RepairOrderEmployeeEarningDetails]
(
	[RepairOrderEmployeeEarningId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_RepairOrderEmployeeEarnings_RepairOrder_Employee]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_RepairOrderEmployeeEarnings_RepairOrder_Employee] ON [dbo].[RepairOrderEmployeeEarnings]
(
	[RepairOrderId] ASC,
	[EmployeeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RepairOrders_Status]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_RepairOrders_Status] ON [dbo].[RepairOrders]
(
	[Status] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_RepairOrdersInvoices_ActiveRepairOrder]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_RepairOrdersInvoices_ActiveRepairOrder] ON [dbo].[RepairOrdersInvoices]
(
	[RepairOrderId] ASC
)
WHERE ([Status]<>(3))
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_RepairOrdersPayments_InvoiceId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_RepairOrdersPayments_InvoiceId] ON [dbo].[RepairOrdersPayments]
(
	[InvoiceId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_StockMovements_PartId_CreatedAt]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_StockMovements_PartId_CreatedAt] ON [dbo].[StockMovements]
(
	[PartId] ASC,
	[CreatedAt] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_StockMovements_ReferenceType]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_StockMovements_ReferenceType] ON [dbo].[StockMovements]
(
	[ReferenceType] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_VehicleCheckIns_CustomerId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_VehicleCheckIns_CustomerId] ON [dbo].[VehicleCheckIns]
(
	[CustomerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_VehicleCheckIns_VehicleId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_VehicleCheckIns_VehicleId] ON [dbo].[VehicleCheckIns]
(
	[VehicleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UQ_VehicleCheckIns_AppointmentId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [UQ_VehicleCheckIns_AppointmentId] ON [dbo].[VehicleCheckIns]
(
	[AppointmentId] ASC
)
WHERE ([AppointmentId] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_VehicleInspections_MechanicId]    Script Date: 12/24/2026 11:37:52 PM ******/
CREATE NONCLUSTERED INDEX [IX_VehicleInspections_MechanicId] ON [dbo].[VehicleInspections]
(
	[MechanicId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Appointments] ADD  CONSTRAINT [DF_Appointments_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Appointments] ADD  CONSTRAINT [DF_Appointments_Status]  DEFAULT ((0)) FOR [Status]
GO
ALTER TABLE [dbo].[CustomerComplaints] ADD  CONSTRAINT [DF_CustomerComplaints_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Customers] ADD  CONSTRAINT [DF_Customers_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[EmployeeCompensations] ADD  CONSTRAINT [DF_EmployeeCompensations_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[EmployeeCompensations] ADD  CONSTRAINT [DF_EmployeeCompensations_UpdatedAt]  DEFAULT (sysutcdatetime()) FOR [UpdatedAt]
GO
ALTER TABLE [dbo].[EmployeePayments] ADD  CONSTRAINT [DF_EmployeePayments_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Employees] ADD  CONSTRAINT [DF_Employees_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Employees] ADD  CONSTRAINT [DF_Employees_RoleId]  DEFAULT ((1)) FOR [RoleId]
GO
ALTER TABLE [dbo].[GeneralSettings] ADD  CONSTRAINT [DF_GeneralSettings_PaymentPeriodByDays]  DEFAULT ((30)) FOR [PaymentPeriodByDays]
GO
ALTER TABLE [dbo].[GeneralSettings] ADD  CONSTRAINT [DF_GeneralSettings_TimeZoneId]  DEFAULT ('UTC') FOR [TimeZoneId]
GO
ALTER TABLE [dbo].[GeneralSettings] ADD  CONSTRAINT [DF_GeneralSettings_DateFormat]  DEFAULT ('dd/MM/yyyy') FOR [DateFormat]
GO
ALTER TABLE [dbo].[GeneralSettings] ADD  CONSTRAINT [DF_GeneralSettings_TimeFormat]  DEFAULT ('24h') FOR [TimeFormat]
GO
ALTER TABLE [dbo].[GeneralSettings] ADD  CONSTRAINT [DF_GeneralSettings_CurrencyCode]  DEFAULT ('USD') FOR [CurrencyCode]
GO
ALTER TABLE [dbo].[GeneralSettings] ADD  CONSTRAINT [DF_GeneralSettings_DistanceUnit]  DEFAULT ('km') FOR [DistanceUnit]
GO
ALTER TABLE [dbo].[InspectionItems] ADD  CONSTRAINT [DF_InspectionItems_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments] ADD  CONSTRAINT [DF_OrdersPreInvoicePayments_PaymentDate]  DEFAULT (sysdatetime()) FOR [PaymentDate]
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments] ADD  CONSTRAINT [DF_OrdersPreInvoicePayments_Status]  DEFAULT ((0)) FOR [Status]
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments] ADD  CONSTRAINT [DF_OrdersPreInvoicePayments_CreatedAt]  DEFAULT (sysdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[PartBrands] ADD  CONSTRAINT [DF_PartsBrands_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[PartCategories] ADD  CONSTRAINT [DF_PartCategories_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Parts] ADD  CONSTRAINT [DF_Parts_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[PartsPurchases] ADD  CONSTRAINT [DF_PartsPurchases_PaymentStatus]  DEFAULT ((1)) FOR [PaymentStatus]
GO
ALTER TABLE [dbo].[PaymentMethods] ADD  CONSTRAINT [DF_PaymentMethods_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[PaymentMethods] ADD  CONSTRAINT [DF_PaymentMethods_CreatedAt]  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[PaymentRefunds] ADD  DEFAULT (sysutcdatetime()) FOR [RefundDate]
GO
ALTER TABLE [dbo].[PaymentRefunds] ADD  DEFAULT ((0)) FOR [Status]
GO
ALTER TABLE [dbo].[PaymentRefunds] ADD  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[PayrollDetails] ADD  CONSTRAINT [DF_PayrollDetails_RepairEarnings]  DEFAULT ((0)) FOR [RepairEarnings]
GO
ALTER TABLE [dbo].[PayrollDetails] ADD  CONSTRAINT [DF_PayrollDetails_MonthlySalary]  DEFAULT ((0)) FOR [MonthlySalary]
GO
ALTER TABLE [dbo].[PayrollDetails] ADD  CONSTRAINT [DF_PayrollDetails_Bonuses]  DEFAULT ((0)) FOR [Bonuses]
GO
ALTER TABLE [dbo].[PayrollDetails] ADD  CONSTRAINT [DF_PayrollDetails_Deductions]  DEFAULT ((0)) FOR [Deductions]
GO
ALTER TABLE [dbo].[PayrollDetails] ADD  CONSTRAINT [DF_PayrollDetails_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[PayrollDetails] ADD  CONSTRAINT [DF_PayrollDetails_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[Payrolls] ADD  CONSTRAINT [DF_Payrolls_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[Payrolls] ADD  CONSTRAINT [DF_Payrolls_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeAdditionalHours] ADD  CONSTRAINT [DF_AmendmentAdditionalHoursRequests_CreatedAt]  DEFAULT (getutcdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployees] ADD  CONSTRAINT [DF_RepairOrderAmendmentServiceEmployees_CreatedAt]  DEFAULT (getutcdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeWorkSessions] ADD  CONSTRAINT [DF_RepairOrderAmendmentServiceEmployeeWorkSessions_CreatedAt]  DEFAULT (getutcdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarningDetails] ADD  CONSTRAINT [DF_RepairOrderEmployeeEarningDetails_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarningDetails] ADD  CONSTRAINT [DF_RepairOrderEmployeeEarningDetails_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarnings] ADD  CONSTRAINT [DF_RepairOrderEmployeeEarnings_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarnings] ADD  CONSTRAINT [DF_RepairOrderEmployeeEarnings_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours] ADD  CONSTRAINT [DF_RepairOrderServiceEmployeeAdditionalHours_ApprovedHours]  DEFAULT ((0)) FOR [ApprovedHours]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours] ADD  CONSTRAINT [DF_RepairOrderServiceEmployeeAdditionalHours_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours] ADD  CONSTRAINT [DF_RepairOrderServiceEmployeeAdditionalHours_RequestedAt]  DEFAULT (sysutcdatetime()) FOR [RequestedAt]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees] ADD  CONSTRAINT [DF_RepairOrderServiceEmployees_AllocatedHours]  DEFAULT ((0)) FOR [AllocatedStandardLaborHours]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees] ADD  CONSTRAINT [DF_RepairOrderServiceEmployees_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees] ADD  CONSTRAINT [DF_RepairOrderServiceEmployees_WorkStatus]  DEFAULT ((1)) FOR [WorkStatus]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeWorkSessions] ADD  CONSTRAINT [DF_RepairOrderServiceEmployeeWorkSessions_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Services] ADD  CONSTRAINT [DF_Services_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[Services] ADD  CONSTRAINT [DF_Services_StandardLaborHours]  DEFAULT ((0)) FOR [StandardLaborHours]
GO
ALTER TABLE [dbo].[StockMovements] ADD  CONSTRAINT [DF_StockMovements_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[SupplierParts] ADD  CONSTRAINT [DF_SupplierParts_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[SupplierParts] ADD  CONSTRAINT [DF_SupplierParts_CreatedAt]  DEFAULT (getdate()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[Suppliers] ADD  CONSTRAINT [DF_Suppliers_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[VehicleCheckInCustomerComplaints] ADD  CONSTRAINT [DF_VehicleCheckInCustomerComplaints_CreatedAt]  DEFAULT (sysutcdatetime()) FOR [CreatedAt]
GO
ALTER TABLE [dbo].[VehicleCheckIns] ADD  CONSTRAINT [DF_VehicleCheckIns_Status]  DEFAULT ((0)) FOR [Status]
GO
ALTER TABLE [dbo].[VehicleFuels] ADD  DEFAULT ((0)) FOR [IsPrimary]
GO
ALTER TABLE [dbo].[VehicleInspections] ADD  CONSTRAINT [DF_VehicleInspections_Status]  DEFAULT ((1)) FOR [Status]
GO
ALTER TABLE [dbo].[Vehicles] ADD  CONSTRAINT [DF_Vehicles_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO
ALTER TABLE [dbo].[AppointmentComplaints]  WITH CHECK ADD  CONSTRAINT [FK_AppointmentComplaints_Appointments] FOREIGN KEY([AppointmentId])
REFERENCES [dbo].[Appointments] ([Id])
GO
ALTER TABLE [dbo].[AppointmentComplaints] CHECK CONSTRAINT [FK_AppointmentComplaints_Appointments]
GO
ALTER TABLE [dbo].[AppointmentComplaints]  WITH CHECK ADD  CONSTRAINT [FK_AppointmentComplaints_CustomerComplaints] FOREIGN KEY([ComplainId])
REFERENCES [dbo].[CustomerComplaints] ([Id])
GO
ALTER TABLE [dbo].[AppointmentComplaints] CHECK CONSTRAINT [FK_AppointmentComplaints_CustomerComplaints]
GO
ALTER TABLE [dbo].[CustomerVehicles]  WITH CHECK ADD  CONSTRAINT [FK_CustomerVehicles_Customers] FOREIGN KEY([CustomerId])
REFERENCES [dbo].[Customers] ([Id])
GO
ALTER TABLE [dbo].[CustomerVehicles] CHECK CONSTRAINT [FK_CustomerVehicles_Customers]
GO
ALTER TABLE [dbo].[CustomerVehicles]  WITH CHECK ADD  CONSTRAINT [FK_CustomerVehicles_Vehicles] FOREIGN KEY([VehicleId])
REFERENCES [dbo].[Vehicles] ([Id])
GO
ALTER TABLE [dbo].[CustomerVehicles] CHECK CONSTRAINT [FK_CustomerVehicles_Vehicles]
GO
ALTER TABLE [dbo].[EmployeeCompensations]  WITH CHECK ADD  CONSTRAINT [FK_EmployeeCompensations_Employees] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[EmployeeCompensations] CHECK CONSTRAINT [FK_EmployeeCompensations_Employees]
GO
ALTER TABLE [dbo].[EmployeePayments]  WITH CHECK ADD  CONSTRAINT [FK_EmployeePayments_Employees] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[EmployeePayments] CHECK CONSTRAINT [FK_EmployeePayments_Employees]
GO
ALTER TABLE [dbo].[EmployeePayments]  WITH CHECK ADD  CONSTRAINT [FK_EmployeePayments_PaymentMethods] FOREIGN KEY([PaymentMethodId])
REFERENCES [dbo].[PaymentMethods] ([Id])
GO
ALTER TABLE [dbo].[EmployeePayments] CHECK CONSTRAINT [FK_EmployeePayments_PaymentMethods]
GO
ALTER TABLE [dbo].[EmployeePayments]  WITH CHECK ADD  CONSTRAINT [FK_EmployeePayments_PayrollDetails] FOREIGN KEY([PayrollDetailId])
REFERENCES [dbo].[PayrollDetails] ([Id])
GO
ALTER TABLE [dbo].[EmployeePayments] CHECK CONSTRAINT [FK_EmployeePayments_PayrollDetails]
GO
ALTER TABLE [dbo].[Employees]  WITH CHECK ADD  CONSTRAINT [FK_Employees_Roles] FOREIGN KEY([RoleId])
REFERENCES [dbo].[Roles] ([Id])
GO
ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [FK_Employees_Roles]
GO
ALTER TABLE [dbo].[Employees]  WITH CHECK ADD  CONSTRAINT [FK_Employees_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [FK_Employees_Users]
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments]  WITH CHECK ADD  CONSTRAINT [FK_OrdersPreInvoicePayments_PaymentMethods] FOREIGN KEY([PaymentMethodId])
REFERENCES [dbo].[PaymentMethods] ([Id])
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments] CHECK CONSTRAINT [FK_OrdersPreInvoicePayments_PaymentMethods]
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments]  WITH CHECK ADD  CONSTRAINT [FK_OrdersPreInvoicePayments_RepairOrders] FOREIGN KEY([RepairOrderId])
REFERENCES [dbo].[RepairOrders] ([Id])
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments] CHECK CONSTRAINT [FK_OrdersPreInvoicePayments_RepairOrders]
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments]  WITH CHECK ADD  CONSTRAINT [FK_OrdersPreInvoicePayments_RepairOrdersInvoices] FOREIGN KEY([InvoiceId])
REFERENCES [dbo].[RepairOrdersInvoices] ([Id])
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments] CHECK CONSTRAINT [FK_OrdersPreInvoicePayments_RepairOrdersInvoices]
GO
ALTER TABLE [dbo].[Parts]  WITH CHECK ADD  CONSTRAINT [FK_Parts_PartBrands] FOREIGN KEY([BrandId])
REFERENCES [dbo].[PartBrands] ([Id])
GO
ALTER TABLE [dbo].[Parts] CHECK CONSTRAINT [FK_Parts_PartBrands]
GO
ALTER TABLE [dbo].[Parts]  WITH CHECK ADD  CONSTRAINT [FK_Parts_PartCategories] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[PartCategories] ([Id])
GO
ALTER TABLE [dbo].[Parts] CHECK CONSTRAINT [FK_Parts_PartCategories]
GO
ALTER TABLE [dbo].[PartsPurchases]  WITH CHECK ADD  CONSTRAINT [FK_PartsPurchases_Suppliers] FOREIGN KEY([SupplierId])
REFERENCES [dbo].[Suppliers] ([Id])
GO
ALTER TABLE [dbo].[PartsPurchases] CHECK CONSTRAINT [FK_PartsPurchases_Suppliers]
GO
ALTER TABLE [dbo].[PaymentRefunds]  WITH CHECK ADD  CONSTRAINT [FK_PaymentRefunds_RepairOrdersPayments] FOREIGN KEY([RepairOrdersPaymentId])
REFERENCES [dbo].[RepairOrdersPayments] ([Id])
GO
ALTER TABLE [dbo].[PaymentRefunds] CHECK CONSTRAINT [FK_PaymentRefunds_RepairOrdersPayments]
GO
ALTER TABLE [dbo].[PayrollDetails]  WITH CHECK ADD  CONSTRAINT [FK_PayrollDetails_Employees] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[PayrollDetails] CHECK CONSTRAINT [FK_PayrollDetails_Employees]
GO
ALTER TABLE [dbo].[PayrollDetails]  WITH CHECK ADD  CONSTRAINT [FK_PayrollDetails_Payrolls] FOREIGN KEY([PayrollId])
REFERENCES [dbo].[Payrolls] ([Id])
GO
ALTER TABLE [dbo].[PayrollDetails] CHECK CONSTRAINT [FK_PayrollDetails_Payrolls]
GO
ALTER TABLE [dbo].[PurchasesItems]  WITH CHECK ADD  CONSTRAINT [FK_PurchasesItems_Parts] FOREIGN KEY([PartId])
REFERENCES [dbo].[Parts] ([Id])
GO
ALTER TABLE [dbo].[PurchasesItems] CHECK CONSTRAINT [FK_PurchasesItems_Parts]
GO
ALTER TABLE [dbo].[PurchasesItems]  WITH CHECK ADD  CONSTRAINT [FK_PurchasesItems_PartsPurchases] FOREIGN KEY([PurchaseId])
REFERENCES [dbo].[PartsPurchases] ([Id])
GO
ALTER TABLE [dbo].[PurchasesItems] CHECK CONSTRAINT [FK_PurchasesItems_PartsPurchases]
GO
ALTER TABLE [dbo].[RefreshTokens]  WITH CHECK ADD  CONSTRAINT [FK_RefreshTokens_ReplacedByToken] FOREIGN KEY([ReplacedByTokenId])
REFERENCES [dbo].[RefreshTokens] ([Id])
GO
ALTER TABLE [dbo].[RefreshTokens] CHECK CONSTRAINT [FK_RefreshTokens_ReplacedByToken]
GO
ALTER TABLE [dbo].[RefreshTokens]  WITH CHECK ADD  CONSTRAINT [FK_RefreshTokens_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([Id])
GO
ALTER TABLE [dbo].[RefreshTokens] CHECK CONSTRAINT [FK_RefreshTokens_Users]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentParts]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderAmendmentParts_Amendments] FOREIGN KEY([AmendmentId])
REFERENCES [dbo].[RepairOrderAmendments] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentParts] CHECK CONSTRAINT [FK_RepairOrderAmendmentParts_Amendments]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentParts]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderAmendmentParts_Parts] FOREIGN KEY([PartId])
REFERENCES [dbo].[Parts] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentParts] CHECK CONSTRAINT [FK_RepairOrderAmendmentParts_Parts]
GO
ALTER TABLE [dbo].[RepairOrderAmendments]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderAmendments_RepairOrders] FOREIGN KEY([RepairOrderId])
REFERENCES [dbo].[RepairOrders] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendments] CHECK CONSTRAINT [FK_RepairOrderAmendments_RepairOrders]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeAdditionalHours]  WITH CHECK ADD  CONSTRAINT [FK_AmendmentAdditionalHoursRequests_AmendmentServiceEmployees] FOREIGN KEY([RepairOrderAmendmentServiceEmployeeId])
REFERENCES [dbo].[RepairOrderAmendmentServiceEmployees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeAdditionalHours] CHECK CONSTRAINT [FK_AmendmentAdditionalHoursRequests_AmendmentServiceEmployees]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeAdditionalHours]  WITH CHECK ADD  CONSTRAINT [FK_AmendmentAdditionalHoursRequests_CreatedBy] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeAdditionalHours] CHECK CONSTRAINT [FK_AmendmentAdditionalHoursRequests_CreatedBy]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeAdditionalHours]  WITH CHECK ADD  CONSTRAINT [FK_AmendmentAdditionalHoursRequests_ReviewedBy] FOREIGN KEY([ReviewedById])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeAdditionalHours] CHECK CONSTRAINT [FK_AmendmentAdditionalHoursRequests_ReviewedBy]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployees]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderAmendmentServiceEmployees_AmendmentServices] FOREIGN KEY([RepairOrderAmendmentServiceId])
REFERENCES [dbo].[RepairOrderAmendmentServices] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployees] CHECK CONSTRAINT [FK_RepairOrderAmendmentServiceEmployees_AmendmentServices]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployees]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderAmendmentServiceEmployees_Employees] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployees] CHECK CONSTRAINT [FK_RepairOrderAmendmentServiceEmployees_Employees]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeWorkSessions]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderAmendmentServiceEmployeeWorkSessions_Employees] FOREIGN KEY([RepairOrderAmendmentServiceEmployeeId])
REFERENCES [dbo].[RepairOrderAmendmentServiceEmployees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeWorkSessions] CHECK CONSTRAINT [FK_RepairOrderAmendmentServiceEmployeeWorkSessions_Employees]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeWorkSessions]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderAmendmentServiceEmployeeWorkSessions_EndedBy] FOREIGN KEY([EndedById])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeWorkSessions] CHECK CONSTRAINT [FK_RepairOrderAmendmentServiceEmployeeWorkSessions_EndedBy]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeWorkSessions]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderAmendmentServiceEmployeeWorkSessions_StartedBy] FOREIGN KEY([StartedById])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServiceEmployeeWorkSessions] CHECK CONSTRAINT [FK_RepairOrderAmendmentServiceEmployeeWorkSessions_StartedBy]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServices]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderAmendmentServices_Amendments] FOREIGN KEY([AmendmentId])
REFERENCES [dbo].[RepairOrderAmendments] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServices] CHECK CONSTRAINT [FK_RepairOrderAmendmentServices_Amendments]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServices]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderAmendmentServices_Services] FOREIGN KEY([ServiceId])
REFERENCES [dbo].[Services] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServices] CHECK CONSTRAINT [FK_RepairOrderAmendmentServices_Services]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarningDetails]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderEmployeeEarningDetails_Earnings] FOREIGN KEY([RepairOrderEmployeeEarningId])
REFERENCES [dbo].[RepairOrderEmployeeEarnings] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarningDetails] CHECK CONSTRAINT [FK_RepairOrderEmployeeEarningDetails_Earnings]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarnings]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderEmployeeEarnings_Employees] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarnings] CHECK CONSTRAINT [FK_RepairOrderEmployeeEarnings_Employees]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarnings]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderEmployeeEarnings_RepairOrders] FOREIGN KEY([RepairOrderId])
REFERENCES [dbo].[RepairOrders] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarnings] CHECK CONSTRAINT [FK_RepairOrderEmployeeEarnings_RepairOrders]
GO
ALTER TABLE [dbo].[RepairOrderParts]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderParts_Parts] FOREIGN KEY([PartId])
REFERENCES [dbo].[Parts] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderParts] CHECK CONSTRAINT [FK_RepairOrderParts_Parts]
GO
ALTER TABLE [dbo].[RepairOrderParts]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderParts_RepairOrders] FOREIGN KEY([RepairOrderId])
REFERENCES [dbo].[RepairOrders] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderParts] CHECK CONSTRAINT [FK_RepairOrderParts_RepairOrders]
GO
ALTER TABLE [dbo].[RepairOrders]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrders_VehicleInspections] FOREIGN KEY([VehicleInspectionId])
REFERENCES [dbo].[VehicleInspections] ([Id])
GO
ALTER TABLE [dbo].[RepairOrders] CHECK CONSTRAINT [FK_RepairOrders_VehicleInspections]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderServiceEmployeeAdditionalHours_Assignment] FOREIGN KEY([RepairOrderServiceEmployeeId])
REFERENCES [dbo].[RepairOrderServiceEmployees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours] CHECK CONSTRAINT [FK_RepairOrderServiceEmployeeAdditionalHours_Assignment]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderServiceEmployeeAdditionalHours_RequestedBy] FOREIGN KEY([RequestedById])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours] CHECK CONSTRAINT [FK_RepairOrderServiceEmployeeAdditionalHours_RequestedBy]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderServiceEmployeeAdditionalHours_ReviewedBy] FOREIGN KEY([ReviewedById])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours] CHECK CONSTRAINT [FK_RepairOrderServiceEmployeeAdditionalHours_ReviewedBy]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderServiceEmployees_Employees] FOREIGN KEY([EmployeeId])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees] CHECK CONSTRAINT [FK_RepairOrderServiceEmployees_Employees]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderServiceEmployees_RepairOrderServices] FOREIGN KEY([RepairOrderServiceId])
REFERENCES [dbo].[RepairOrderServices] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees] CHECK CONSTRAINT [FK_RepairOrderServiceEmployees_RepairOrderServices]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeWorkSessions]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderServiceEmployeeWorkSessions_Assignment] FOREIGN KEY([RepairOrderServiceEmployeeId])
REFERENCES [dbo].[RepairOrderServiceEmployees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeWorkSessions] CHECK CONSTRAINT [FK_RepairOrderServiceEmployeeWorkSessions_Assignment]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeWorkSessions]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderServiceEmployeeWorkSessions_EndedBy] FOREIGN KEY([EndedById])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeWorkSessions] CHECK CONSTRAINT [FK_RepairOrderServiceEmployeeWorkSessions_EndedBy]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeWorkSessions]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderServiceEmployeeWorkSessions_StartedBy] FOREIGN KEY([StartedById])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeWorkSessions] CHECK CONSTRAINT [FK_RepairOrderServiceEmployeeWorkSessions_StartedBy]
GO
ALTER TABLE [dbo].[RepairOrderServices]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderServices_RepairOrders] FOREIGN KEY([RepairOrderId])
REFERENCES [dbo].[RepairOrders] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderServices] CHECK CONSTRAINT [FK_RepairOrderServices_RepairOrders]
GO
ALTER TABLE [dbo].[RepairOrderServices]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrderServices_Services] FOREIGN KEY([ServiceId])
REFERENCES [dbo].[Services] ([Id])
GO
ALTER TABLE [dbo].[RepairOrderServices] CHECK CONSTRAINT [FK_RepairOrderServices_Services]
GO
ALTER TABLE [dbo].[RepairOrdersInvoices]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrdersInvoices_RepairOrders] FOREIGN KEY([RepairOrderId])
REFERENCES [dbo].[RepairOrders] ([Id])
GO
ALTER TABLE [dbo].[RepairOrdersInvoices] CHECK CONSTRAINT [FK_RepairOrdersInvoices_RepairOrders]
GO
ALTER TABLE [dbo].[RepairOrdersPayments]  WITH CHECK ADD  CONSTRAINT [FK_RepairOrdersPayments_RepairOrdersInvoices] FOREIGN KEY([InvoiceId])
REFERENCES [dbo].[RepairOrdersInvoices] ([Id])
GO
ALTER TABLE [dbo].[RepairOrdersPayments] CHECK CONSTRAINT [FK_RepairOrdersPayments_RepairOrdersInvoices]
GO
ALTER TABLE [dbo].[StockMovements]  WITH CHECK ADD  CONSTRAINT [FK_StockMovements_Parts] FOREIGN KEY([PartId])
REFERENCES [dbo].[Parts] ([Id])
GO
ALTER TABLE [dbo].[StockMovements] CHECK CONSTRAINT [FK_StockMovements_Parts]
GO
ALTER TABLE [dbo].[StockReservations]  WITH CHECK ADD  CONSTRAINT [FK_StockReservations_Parts] FOREIGN KEY([PartId])
REFERENCES [dbo].[Parts] ([Id])
GO
ALTER TABLE [dbo].[StockReservations] CHECK CONSTRAINT [FK_StockReservations_Parts]
GO
ALTER TABLE [dbo].[StockReservations]  WITH CHECK ADD  CONSTRAINT [FK_StockReservations_RepairOrderAmendmentParts] FOREIGN KEY([RepairOrderAmendmentPartId])
REFERENCES [dbo].[RepairOrderAmendmentParts] ([Id])
GO
ALTER TABLE [dbo].[StockReservations] CHECK CONSTRAINT [FK_StockReservations_RepairOrderAmendmentParts]
GO
ALTER TABLE [dbo].[StockReservations]  WITH CHECK ADD  CONSTRAINT [FK_StockReservations_RepairOrderParts] FOREIGN KEY([RepairOrderPartId])
REFERENCES [dbo].[RepairOrderParts] ([Id])
GO
ALTER TABLE [dbo].[StockReservations] CHECK CONSTRAINT [FK_StockReservations_RepairOrderParts]
GO
ALTER TABLE [dbo].[SupplierParts]  WITH CHECK ADD  CONSTRAINT [FK_SupplierParts_Parts] FOREIGN KEY([PartId])
REFERENCES [dbo].[Parts] ([Id])
GO
ALTER TABLE [dbo].[SupplierParts] CHECK CONSTRAINT [FK_SupplierParts_Parts]
GO
ALTER TABLE [dbo].[SupplierParts]  WITH CHECK ADD  CONSTRAINT [FK_SupplierParts_Suppliers] FOREIGN KEY([SupplierId])
REFERENCES [dbo].[Suppliers] ([Id])
GO
ALTER TABLE [dbo].[SupplierParts] CHECK CONSTRAINT [FK_SupplierParts_Suppliers]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_People] FOREIGN KEY([PersonId])
REFERENCES [dbo].[People] ([Id])
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_People]
GO
ALTER TABLE [dbo].[VehicleCheckInCustomerComplaints]  WITH CHECK ADD  CONSTRAINT [FK_VehicleCheckInCustomerComplaints_CustomerComplaints] FOREIGN KEY([CustomerComplaintId])
REFERENCES [dbo].[CustomerComplaints] ([Id])
GO
ALTER TABLE [dbo].[VehicleCheckInCustomerComplaints] CHECK CONSTRAINT [FK_VehicleCheckInCustomerComplaints_CustomerComplaints]
GO
ALTER TABLE [dbo].[VehicleCheckInCustomerComplaints]  WITH CHECK ADD  CONSTRAINT [FK_VehicleCheckInCustomerComplaints_VehicleCheckIns] FOREIGN KEY([VehicleCheckInId])
REFERENCES [dbo].[VehicleCheckIns] ([Id])
GO
ALTER TABLE [dbo].[VehicleCheckInCustomerComplaints] CHECK CONSTRAINT [FK_VehicleCheckInCustomerComplaints_VehicleCheckIns]
GO
ALTER TABLE [dbo].[VehicleCheckIns]  WITH CHECK ADD  CONSTRAINT [FK_VehicleCheckIns_Appointments] FOREIGN KEY([AppointmentId])
REFERENCES [dbo].[Appointments] ([Id])
GO
ALTER TABLE [dbo].[VehicleCheckIns] CHECK CONSTRAINT [FK_VehicleCheckIns_Appointments]
GO
ALTER TABLE [dbo].[VehicleCheckIns]  WITH CHECK ADD  CONSTRAINT [FK_VehicleCheckIns_Customers] FOREIGN KEY([CustomerId])
REFERENCES [dbo].[Customers] ([Id])
GO
ALTER TABLE [dbo].[VehicleCheckIns] CHECK CONSTRAINT [FK_VehicleCheckIns_Customers]
GO
ALTER TABLE [dbo].[VehicleCheckIns]  WITH CHECK ADD  CONSTRAINT [FK_VehicleCheckIns_Employees_CreatedById] FOREIGN KEY([CreatedById])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[VehicleCheckIns] CHECK CONSTRAINT [FK_VehicleCheckIns_Employees_CreatedById]
GO
ALTER TABLE [dbo].[VehicleCheckIns]  WITH CHECK ADD  CONSTRAINT [FK_VehicleCheckIns_Vehicles] FOREIGN KEY([VehicleId])
REFERENCES [dbo].[Vehicles] ([Id])
GO
ALTER TABLE [dbo].[VehicleCheckIns] CHECK CONSTRAINT [FK_VehicleCheckIns_Vehicles]
GO
ALTER TABLE [dbo].[VehicleDamageImages]  WITH CHECK ADD  CONSTRAINT [FK_VehicleDamageImages_VehicleCheckIns] FOREIGN KEY([VehicleCheckInId])
REFERENCES [dbo].[VehicleCheckIns] ([Id])
GO
ALTER TABLE [dbo].[VehicleDamageImages] CHECK CONSTRAINT [FK_VehicleDamageImages_VehicleCheckIns]
GO
ALTER TABLE [dbo].[VehicleFuels]  WITH CHECK ADD  CONSTRAINT [FK_VehicleFuels_FuelTypes] FOREIGN KEY([FuelTypeId])
REFERENCES [dbo].[FuelTypes] ([Id])
GO
ALTER TABLE [dbo].[VehicleFuels] CHECK CONSTRAINT [FK_VehicleFuels_FuelTypes]
GO
ALTER TABLE [dbo].[VehicleFuels]  WITH CHECK ADD  CONSTRAINT [FK_VehicleFuels_Vehicles] FOREIGN KEY([VehicleId])
REFERENCES [dbo].[Vehicles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[VehicleFuels] CHECK CONSTRAINT [FK_VehicleFuels_Vehicles]
GO
ALTER TABLE [dbo].[VehicleInspectionItems]  WITH CHECK ADD  CONSTRAINT [FK_VehicleInspectionItems_InspectionItems] FOREIGN KEY([InspectionItemId])
REFERENCES [dbo].[InspectionItems] ([Id])
GO
ALTER TABLE [dbo].[VehicleInspectionItems] CHECK CONSTRAINT [FK_VehicleInspectionItems_InspectionItems]
GO
ALTER TABLE [dbo].[VehicleInspectionItems]  WITH CHECK ADD  CONSTRAINT [FK_VehicleInspectionItems_VehicleInspections] FOREIGN KEY([VehicleInspectionId])
REFERENCES [dbo].[VehicleInspections] ([Id])
GO
ALTER TABLE [dbo].[VehicleInspectionItems] CHECK CONSTRAINT [FK_VehicleInspectionItems_VehicleInspections]
GO
ALTER TABLE [dbo].[VehicleInspections]  WITH CHECK ADD  CONSTRAINT [FK_VehicleInspections_Employees] FOREIGN KEY([MechanicId])
REFERENCES [dbo].[Employees] ([Id])
GO
ALTER TABLE [dbo].[VehicleInspections] CHECK CONSTRAINT [FK_VehicleInspections_Employees]
GO
ALTER TABLE [dbo].[VehicleInspections]  WITH CHECK ADD  CONSTRAINT [FK_VehicleInspections_VehicleCheckIns] FOREIGN KEY([VehicleCheckInId])
REFERENCES [dbo].[VehicleCheckIns] ([Id])
GO
ALTER TABLE [dbo].[VehicleInspections] CHECK CONSTRAINT [FK_VehicleInspections_VehicleCheckIns]
GO
ALTER TABLE [dbo].[VehicleInspectionsParts]  WITH CHECK ADD  CONSTRAINT [FK_VehicleInspectionsParts_Parts] FOREIGN KEY([PartId])
REFERENCES [dbo].[Parts] ([Id])
GO
ALTER TABLE [dbo].[VehicleInspectionsParts] CHECK CONSTRAINT [FK_VehicleInspectionsParts_Parts]
GO
ALTER TABLE [dbo].[VehicleInspectionsParts]  WITH CHECK ADD  CONSTRAINT [FK_VehicleInspectionsParts_VehicleInspections] FOREIGN KEY([VehicleInspectionId])
REFERENCES [dbo].[VehicleInspections] ([Id])
GO
ALTER TABLE [dbo].[VehicleInspectionsParts] CHECK CONSTRAINT [FK_VehicleInspectionsParts_VehicleInspections]
GO
ALTER TABLE [dbo].[VehicleInspectionsServices]  WITH CHECK ADD  CONSTRAINT [FK_VehicleInspectionsServices_Services] FOREIGN KEY([ServiceId])
REFERENCES [dbo].[Services] ([Id])
GO
ALTER TABLE [dbo].[VehicleInspectionsServices] CHECK CONSTRAINT [FK_VehicleInspectionsServices_Services]
GO
ALTER TABLE [dbo].[VehicleInspectionsServices]  WITH CHECK ADD  CONSTRAINT [FK_VehicleInspectionsServices_VehicleInspections] FOREIGN KEY([VehicleInspectionId])
REFERENCES [dbo].[VehicleInspections] ([Id])
GO
ALTER TABLE [dbo].[VehicleInspectionsServices] CHECK CONSTRAINT [FK_VehicleInspectionsServices_VehicleInspections]
GO
ALTER TABLE [dbo].[VehicleModels]  WITH CHECK ADD  CONSTRAINT [FK_VehicleModels_VehicleCompanies] FOREIGN KEY([CompanyId])
REFERENCES [dbo].[VehicleCompanies] ([Id])
GO
ALTER TABLE [dbo].[VehicleModels] CHECK CONSTRAINT [FK_VehicleModels_VehicleCompanies]
GO
ALTER TABLE [dbo].[VehicleModels]  WITH CHECK ADD  CONSTRAINT [FK_VehicleModels_VehicleTypes] FOREIGN KEY([VehicleTypeId])
REFERENCES [dbo].[VehicleTypes] ([Id])
GO
ALTER TABLE [dbo].[VehicleModels] CHECK CONSTRAINT [FK_VehicleModels_VehicleTypes]
GO
ALTER TABLE [dbo].[Vehicles]  WITH CHECK ADD  CONSTRAINT [FK_Vehicles_VehicleCompanies] FOREIGN KEY([CompanyId])
REFERENCES [dbo].[VehicleCompanies] ([Id])
GO
ALTER TABLE [dbo].[Vehicles] CHECK CONSTRAINT [FK_Vehicles_VehicleCompanies]
GO
ALTER TABLE [dbo].[Vehicles]  WITH CHECK ADD  CONSTRAINT [FK_Vehicles_VehicleModels] FOREIGN KEY([ModelId])
REFERENCES [dbo].[VehicleModels] ([Id])
GO
ALTER TABLE [dbo].[Vehicles] CHECK CONSTRAINT [FK_Vehicles_VehicleModels]
GO
ALTER TABLE [dbo].[VehiclesRepair]  WITH CHECK ADD  CONSTRAINT [FK_VehiclesRepair_RepairOrders] FOREIGN KEY([RepairOrderId])
REFERENCES [dbo].[RepairOrders] ([Id])
GO
ALTER TABLE [dbo].[VehiclesRepair] CHECK CONSTRAINT [FK_VehiclesRepair_RepairOrders]
GO
ALTER TABLE [dbo].[EmployeeCompensations]  WITH CHECK ADD  CONSTRAINT [CK_EmployeeCompensations_Amount] CHECK  (([Amount]>(0)))
GO
ALTER TABLE [dbo].[EmployeeCompensations] CHECK CONSTRAINT [CK_EmployeeCompensations_Amount]
GO
ALTER TABLE [dbo].[EmployeeCompensations]  WITH CHECK ADD  CONSTRAINT [CK_EmployeeCompensations_CompensationType] CHECK  (([CompensationType]=(3) OR [CompensationType]=(2) OR [CompensationType]=(1)))
GO
ALTER TABLE [dbo].[EmployeeCompensations] CHECK CONSTRAINT [CK_EmployeeCompensations_CompensationType]
GO
ALTER TABLE [dbo].[EmployeePayments]  WITH CHECK ADD  CONSTRAINT [CK_EmployeePayments_Amount] CHECK  (([Amount]>(0)))
GO
ALTER TABLE [dbo].[EmployeePayments] CHECK CONSTRAINT [CK_EmployeePayments_Amount]
GO
ALTER TABLE [dbo].[GeneralSettings]  WITH CHECK ADD  CONSTRAINT [CK_GeneralSettings_PaymentPeriodByDays] CHECK  (([PaymentPeriodByDays]>(0)))
GO
ALTER TABLE [dbo].[GeneralSettings] CHECK CONSTRAINT [CK_GeneralSettings_PaymentPeriodByDays]
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments]  WITH CHECK ADD  CONSTRAINT [CK_OrdersPreInvoicePayments_Amount] CHECK  (([Amount]>(0)))
GO
ALTER TABLE [dbo].[OrdersPreInvoicePayments] CHECK CONSTRAINT [CK_OrdersPreInvoicePayments_Amount]
GO
ALTER TABLE [dbo].[Parts]  WITH CHECK ADD  CONSTRAINT [CK_Parts_CostPrice] CHECK  (([CostPrice]>=(0)))
GO
ALTER TABLE [dbo].[Parts] CHECK CONSTRAINT [CK_Parts_CostPrice]
GO
ALTER TABLE [dbo].[Parts]  WITH CHECK ADD  CONSTRAINT [CK_Parts_MinimumStock] CHECK  (([MinimumStock]>=(0)))
GO
ALTER TABLE [dbo].[Parts] CHECK CONSTRAINT [CK_Parts_MinimumStock]
GO
ALTER TABLE [dbo].[Parts]  WITH CHECK ADD  CONSTRAINT [CK_Parts_QuantityInStock] CHECK  (([QuantityInStock]>=(0)))
GO
ALTER TABLE [dbo].[Parts] CHECK CONSTRAINT [CK_Parts_QuantityInStock]
GO
ALTER TABLE [dbo].[Parts]  WITH CHECK ADD  CONSTRAINT [CK_Parts_SellingPrice] CHECK  (([SellingPrice]>=(0)))
GO
ALTER TABLE [dbo].[Parts] CHECK CONSTRAINT [CK_Parts_SellingPrice]
GO
ALTER TABLE [dbo].[PartsPurchases]  WITH CHECK ADD  CONSTRAINT [CK_PartsPurchases_TotalAmount] CHECK  (([TotalAmount]>=(0)))
GO
ALTER TABLE [dbo].[PartsPurchases] CHECK CONSTRAINT [CK_PartsPurchases_TotalAmount]
GO
ALTER TABLE [dbo].[PaymentRefunds]  WITH CHECK ADD  CONSTRAINT [CK_PaymentRefunds_Amount] CHECK  (([Amount]>(0)))
GO
ALTER TABLE [dbo].[PaymentRefunds] CHECK CONSTRAINT [CK_PaymentRefunds_Amount]
GO
ALTER TABLE [dbo].[PayrollDetails]  WITH CHECK ADD  CONSTRAINT [CK_PayrollDetails_Amounts] CHECK  (([RepairEarnings]>=(0) AND [MonthlySalary]>=(0) AND [Bonuses]>=(0) AND [Deductions]>=(0) AND [NetAmount]>=(0) AND [NetAmount]=((([RepairEarnings]+[MonthlySalary])+[Bonuses])-[Deductions])))
GO
ALTER TABLE [dbo].[PayrollDetails] CHECK CONSTRAINT [CK_PayrollDetails_Amounts]
GO
ALTER TABLE [dbo].[Payrolls]  WITH CHECK ADD  CONSTRAINT [CK_Payrolls_Period] CHECK  (([PeriodStart]<=[PeriodEnd]))
GO
ALTER TABLE [dbo].[Payrolls] CHECK CONSTRAINT [CK_Payrolls_Period]
GO
ALTER TABLE [dbo].[Payrolls]  WITH CHECK ADD  CONSTRAINT [CK_Payrolls_Status] CHECK  (([Status]=(2) OR [Status]=(1)))
GO
ALTER TABLE [dbo].[Payrolls] CHECK CONSTRAINT [CK_Payrolls_Status]
GO
ALTER TABLE [dbo].[PurchasesItems]  WITH CHECK ADD  CONSTRAINT [CK_PurchasesItems_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[PurchasesItems] CHECK CONSTRAINT [CK_PurchasesItems_Quantity]
GO
ALTER TABLE [dbo].[PurchasesItems]  WITH CHECK ADD  CONSTRAINT [CK_PurchasesItems_TotalPrice] CHECK  (([TotalPrice]>=(0)))
GO
ALTER TABLE [dbo].[PurchasesItems] CHECK CONSTRAINT [CK_PurchasesItems_TotalPrice]
GO
ALTER TABLE [dbo].[PurchasesItems]  WITH CHECK ADD  CONSTRAINT [CK_PurchasesItems_UnitCost] CHECK  (([UnitCost]>=(0)))
GO
ALTER TABLE [dbo].[PurchasesItems] CHECK CONSTRAINT [CK_PurchasesItems_UnitCost]
GO
ALTER TABLE [dbo].[RefreshTokens]  WITH CHECK ADD  CONSTRAINT [CK_RefreshTokens_Expiry] CHECK  (([ExpiresAt]>[CreatedAt]))
GO
ALTER TABLE [dbo].[RefreshTokens] CHECK CONSTRAINT [CK_RefreshTokens_Expiry]
GO
ALTER TABLE [dbo].[RefreshTokens]  WITH CHECK ADD  CONSTRAINT [CK_RefreshTokens_RevokedAt] CHECK  (([RevokedAt] IS NULL OR [RevokedAt]>=[CreatedAt]))
GO
ALTER TABLE [dbo].[RefreshTokens] CHECK CONSTRAINT [CK_RefreshTokens_RevokedAt]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentParts]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderAmendmentParts_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[RepairOrderAmendmentParts] CHECK CONSTRAINT [CK_RepairOrderAmendmentParts_Quantity]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentParts]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderAmendmentParts_TotalPrice] CHECK  (([TotalPrice]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderAmendmentParts] CHECK CONSTRAINT [CK_RepairOrderAmendmentParts_TotalPrice]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentParts]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderAmendmentParts_UnitPrice] CHECK  (([UnitPrice]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderAmendmentParts] CHECK CONSTRAINT [CK_RepairOrderAmendmentParts_UnitPrice]
GO
ALTER TABLE [dbo].[RepairOrderAmendments]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderAmendments_Status] CHECK  (([Status]=(3) OR [Status]=(2) OR [Status]=(1)))
GO
ALTER TABLE [dbo].[RepairOrderAmendments] CHECK CONSTRAINT [CK_RepairOrderAmendments_Status]
GO
ALTER TABLE [dbo].[RepairOrderAmendments]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderAmendments_TotalAmount] CHECK  (([TotalAmount]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderAmendments] CHECK CONSTRAINT [CK_RepairOrderAmendments_TotalAmount]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServices]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderAmendmentServices_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServices] CHECK CONSTRAINT [CK_RepairOrderAmendmentServices_Quantity]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServices]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderAmendmentServices_TotalPrice] CHECK  (([TotalPrice]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServices] CHECK CONSTRAINT [CK_RepairOrderAmendmentServices_TotalPrice]
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServices]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderAmendmentServices_UnitPrice] CHECK  (([UnitPrice]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderAmendmentServices] CHECK CONSTRAINT [CK_RepairOrderAmendmentServices_UnitPrice]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarningDetails]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderEmployeeEarningDetails_Amount] CHECK  (([Amount]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarningDetails] CHECK CONSTRAINT [CK_RepairOrderEmployeeEarningDetails_Amount]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarningDetails]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderEmployeeEarningDetails_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarningDetails] CHECK CONSTRAINT [CK_RepairOrderEmployeeEarningDetails_Quantity]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarningDetails]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderEmployeeEarningDetails_Rate] CHECK  (([Rate]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarningDetails] CHECK CONSTRAINT [CK_RepairOrderEmployeeEarningDetails_Rate]
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarnings]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderEmployeeEarnings_TotalEarnings] CHECK  (([TotalEarnings]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderEmployeeEarnings] CHECK CONSTRAINT [CK_RepairOrderEmployeeEarnings_TotalEarnings]
GO
ALTER TABLE [dbo].[RepairOrderParts]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderParts_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[RepairOrderParts] CHECK CONSTRAINT [CK_RepairOrderParts_Quantity]
GO
ALTER TABLE [dbo].[RepairOrderParts]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderParts_TotalPrice] CHECK  (([TotalPrice]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderParts] CHECK CONSTRAINT [CK_RepairOrderParts_TotalPrice]
GO
ALTER TABLE [dbo].[RepairOrderParts]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderParts_UnitPrice] CHECK  (([UnitPrice]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderParts] CHECK CONSTRAINT [CK_RepairOrderParts_UnitPrice]
GO
ALTER TABLE [dbo].[RepairOrders]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrders_TotalPrice] CHECK  (([TotalPrice]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrders] CHECK CONSTRAINT [CK_RepairOrders_TotalPrice]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServiceEmployeeAdditionalHours_ApprovedHours] CHECK  (([ApprovedHours]>=(0) AND [ApprovedHours]<=[RequestedHours]))
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours] CHECK CONSTRAINT [CK_RepairOrderServiceEmployeeAdditionalHours_ApprovedHours]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServiceEmployeeAdditionalHours_RequestedHours] CHECK  (([RequestedHours]>(0)))
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours] CHECK CONSTRAINT [CK_RepairOrderServiceEmployeeAdditionalHours_RequestedHours]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServiceEmployeeAdditionalHours_Status] CHECK  (([Status]=(4) OR [Status]=(3) OR [Status]=(2) OR [Status]=(1)))
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeAdditionalHours] CHECK CONSTRAINT [CK_RepairOrderServiceEmployeeAdditionalHours_Status]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServiceEmployees_AllocatedHours] CHECK  (([AllocatedStandardLaborHours]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees] CHECK CONSTRAINT [CK_RepairOrderServiceEmployees_AllocatedHours]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServiceEmployees_CompensationRate] CHECK  (([CompensationRate]>(0)))
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees] CHECK CONSTRAINT [CK_RepairOrderServiceEmployees_CompensationRate]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServiceEmployees_CompensationType] CHECK  (([CompensationType]=(3) OR [CompensationType]=(2) OR [CompensationType]=(1)))
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees] CHECK CONSTRAINT [CK_RepairOrderServiceEmployees_CompensationType]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServiceEmployees_WorkStatus] CHECK  (([WorkStatus]=(4) OR [WorkStatus]=(3) OR [WorkStatus]=(2) OR [WorkStatus]=(1)))
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployees] CHECK CONSTRAINT [CK_RepairOrderServiceEmployees_WorkStatus]
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeWorkSessions]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServiceEmployeeWorkSessions_Time] CHECK  (([EndedAt] IS NULL OR [EndedAt]>[StartedAt]))
GO
ALTER TABLE [dbo].[RepairOrderServiceEmployeeWorkSessions] CHECK CONSTRAINT [CK_RepairOrderServiceEmployeeWorkSessions_Time]
GO
ALTER TABLE [dbo].[RepairOrderServices]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServices_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[RepairOrderServices] CHECK CONSTRAINT [CK_RepairOrderServices_Quantity]
GO
ALTER TABLE [dbo].[RepairOrderServices]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServices_TotalPrice] CHECK  (([TotalPrice]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderServices] CHECK CONSTRAINT [CK_RepairOrderServices_TotalPrice]
GO
ALTER TABLE [dbo].[RepairOrderServices]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrderServices_UnitPrice] CHECK  (([UnitPrice]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrderServices] CHECK CONSTRAINT [CK_RepairOrderServices_UnitPrice]
GO
ALTER TABLE [dbo].[RepairOrdersInvoices]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrdersInvoices_TotalAmount] CHECK  (([TotalAmount]>=(0)))
GO
ALTER TABLE [dbo].[RepairOrdersInvoices] CHECK CONSTRAINT [CK_RepairOrdersInvoices_TotalAmount]
GO
ALTER TABLE [dbo].[RepairOrdersPayments]  WITH CHECK ADD  CONSTRAINT [CK_RepairOrdersPayments_Amount] CHECK  (([Amount]>(0)))
GO
ALTER TABLE [dbo].[RepairOrdersPayments] CHECK CONSTRAINT [CK_RepairOrdersPayments_Amount]
GO
ALTER TABLE [dbo].[Services]  WITH CHECK ADD  CONSTRAINT [CK_Services_Price] CHECK  (([Price]>=(0)))
GO
ALTER TABLE [dbo].[Services] CHECK CONSTRAINT [CK_Services_Price]
GO
ALTER TABLE [dbo].[StockMovements]  WITH CHECK ADD  CONSTRAINT [CK_StockMovements_MovementType] CHECK  (([MovementType]>=(1) AND [MovementType]<=(6)))
GO
ALTER TABLE [dbo].[StockMovements] CHECK CONSTRAINT [CK_StockMovements_MovementType]
GO
ALTER TABLE [dbo].[StockMovements]  WITH CHECK ADD  CONSTRAINT [CK_StockMovements_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[StockMovements] CHECK CONSTRAINT [CK_StockMovements_Quantity]
GO
ALTER TABLE [dbo].[StockMovements]  WITH CHECK ADD  CONSTRAINT [CK_StockMovements_QuantityAfter] CHECK  (([QuantityAfter]>=(0)))
GO
ALTER TABLE [dbo].[StockMovements] CHECK CONSTRAINT [CK_StockMovements_QuantityAfter]
GO
ALTER TABLE [dbo].[StockMovements]  WITH CHECK ADD  CONSTRAINT [CK_StockMovements_QuantityBefore] CHECK  (([QuantityBefore]>=(0)))
GO
ALTER TABLE [dbo].[StockMovements] CHECK CONSTRAINT [CK_StockMovements_QuantityBefore]
GO
ALTER TABLE [dbo].[StockReservations]  WITH CHECK ADD  CONSTRAINT [CK_StockReservations_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[StockReservations] CHECK CONSTRAINT [CK_StockReservations_Quantity]
GO
ALTER TABLE [dbo].[StockReservations]  WITH CHECK ADD  CONSTRAINT [CK_StockReservations_Reference] CHECK  (([RepairOrderPartId] IS NOT NULL AND [RepairOrderAmendmentPartId] IS NULL OR [RepairOrderPartId] IS NULL AND [RepairOrderAmendmentPartId] IS NOT NULL))
GO
ALTER TABLE [dbo].[StockReservations] CHECK CONSTRAINT [CK_StockReservations_Reference]
GO
ALTER TABLE [dbo].[StockReservations]  WITH CHECK ADD  CONSTRAINT [CK_StockReservations_Status] CHECK  (([Status]=(3) OR [Status]=(2) OR [Status]=(1)))
GO
ALTER TABLE [dbo].[StockReservations] CHECK CONSTRAINT [CK_StockReservations_Status]
GO
ALTER TABLE [dbo].[VehicleCheckIns]  WITH CHECK ADD  CONSTRAINT [CK_VehicleCheckIns_FuelLevel] CHECK  (([FuelLevel]=(4) OR [FuelLevel]=(3) OR [FuelLevel]=(2) OR [FuelLevel]=(1) OR [FuelLevel]=(0)))
GO
ALTER TABLE [dbo].[VehicleCheckIns] CHECK CONSTRAINT [CK_VehicleCheckIns_FuelLevel]
GO
ALTER TABLE [dbo].[VehicleCheckIns]  WITH CHECK ADD  CONSTRAINT [CK_VehicleCheckIns_Status] CHECK  (([Status]=(3) OR [Status]=(2) OR [Status]=(1) OR [Status]=(0)))
GO
ALTER TABLE [dbo].[VehicleCheckIns] CHECK CONSTRAINT [CK_VehicleCheckIns_Status]
GO
ALTER TABLE [dbo].[VehicleInspectionsParts]  WITH CHECK ADD  CONSTRAINT [CK_VehicleInspectionsParts_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[VehicleInspectionsParts] CHECK CONSTRAINT [CK_VehicleInspectionsParts_Quantity]
GO
ALTER TABLE [dbo].[Vehicles]  WITH CHECK ADD  CONSTRAINT [CK_Vehicles_Mileage] CHECK  (([Mileage]>=(0)))
GO
ALTER TABLE [dbo].[Vehicles] CHECK CONSTRAINT [CK_Vehicles_Mileage]
GO
ALTER TABLE [dbo].[Vehicles]  WITH CHECK ADD  CONSTRAINT [CK_Vehicles_Year] CHECK  (([Year]>=(1886) AND [Year]<=(2100)))
GO
ALTER TABLE [dbo].[Vehicles] CHECK CONSTRAINT [CK_Vehicles_Year]
GO
ALTER TABLE [dbo].[VehiclesRepair]  WITH CHECK ADD  CONSTRAINT [CK_VehiclesRepair_EndDateTime] CHECK  (([EndDateTime] IS NULL OR [EndDateTime]>=[StartDateTime]))
GO
ALTER TABLE [dbo].[VehiclesRepair] CHECK CONSTRAINT [CK_VehiclesRepair_EndDateTime]
GO
