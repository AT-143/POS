--
-- PostgreSQL database dump
--

\restrict ALndqDuXbWog1FnrRJCHldwisfWqbGa4Evxb5eC1QxA24Ro180Jecw29LpijpbV

-- Dumped from database version 18.7 (70668ff2)
-- Dumped by pg_dump version 18.7

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

ALTER TABLE IF EXISTS ONLY public."Users" DROP CONSTRAINT IF EXISTS "FK_Users_Branches_BranchId";
ALTER TABLE IF EXISTS ONLY public."UserRoles" DROP CONSTRAINT IF EXISTS "FK_UserRoles_Users_UserId";
ALTER TABLE IF EXISTS ONLY public."UserRoles" DROP CONSTRAINT IF EXISTS "FK_UserRoles_Roles_RoleId";
ALTER TABLE IF EXISTS ONLY public."Terminals" DROP CONSTRAINT IF EXISTS "FK_Terminals_Devices_DeviceId";
ALTER TABLE IF EXISTS ONLY public."Terminal" DROP CONSTRAINT IF EXISTS "FK_Terminal_Devices_DeviceId";
ALTER TABLE IF EXISTS ONLY public."RolePermissions" DROP CONSTRAINT IF EXISTS "FK_RolePermissions_Roles_RoleId";
ALTER TABLE IF EXISTS ONLY public."RolePermissions" DROP CONSTRAINT IF EXISTS "FK_RolePermissions_Permissions_PermissionId";
ALTER TABLE IF EXISTS ONLY public."RefreshTokens" DROP CONSTRAINT IF EXISTS "FK_RefreshTokens_Users_UserId";
ALTER TABLE IF EXISTS ONLY public."Products" DROP CONSTRAINT IF EXISTS "FK_Products_TaxClassifications_TaxClassificationId";
ALTER TABLE IF EXISTS ONLY public."Products" DROP CONSTRAINT IF EXISTS "FK_Products_Categories_CategoryId";
ALTER TABLE IF EXISTS ONLY public."ProductVariants" DROP CONSTRAINT IF EXISTS "FK_ProductVariants_Products_ProductId";
ALTER TABLE IF EXISTS ONLY public."PrintJobs" DROP CONSTRAINT IF EXISTS "FK_PrintJobs_Printers_PrinterId";
ALTER TABLE IF EXISTS ONLY public."Payments" DROP CONSTRAINT IF EXISTS "FK_Payments_Bills_BillId";
ALTER TABLE IF EXISTS ONLY public."Orders" DROP CONSTRAINT IF EXISTS "FK_Orders_DiningTables_DiningTableId";
ALTER TABLE IF EXISTS ONLY public."OrderItems" DROP CONSTRAINT IF EXISTS "FK_OrderItems_Orders_OrderId";
ALTER TABLE IF EXISTS ONLY public."KotTicketItems" DROP CONSTRAINT IF EXISTS "FK_KotTicketItems_KotTickets_KotTicketId";
ALTER TABLE IF EXISTS ONLY public."KitchenStations" DROP CONSTRAINT IF EXISTS "FK_KitchenStations_Printers_DefaultPrinterId1";
ALTER TABLE IF EXISTS ONLY public."InvoiceTemplateAssignments" DROP CONSTRAINT IF EXISTS "FK_InvoiceTemplateAssignments_InvoiceTemplates_InvoiceTemplate~";
ALTER TABLE IF EXISTS ONLY public."Branches" DROP CONSTRAINT IF EXISTS "FK_Branches_Organizations_OrganizationId";
ALTER TABLE IF EXISTS ONLY public."BillItems" DROP CONSTRAINT IF EXISTS "FK_BillItems_Bills_BillId";
ALTER TABLE IF EXISTS ONLY neon_auth.session DROP CONSTRAINT IF EXISTS "session_userId_fkey";
ALTER TABLE IF EXISTS ONLY neon_auth.member DROP CONSTRAINT IF EXISTS "member_userId_fkey";
ALTER TABLE IF EXISTS ONLY neon_auth.member DROP CONSTRAINT IF EXISTS "member_organizationId_fkey";
ALTER TABLE IF EXISTS ONLY neon_auth.invitation DROP CONSTRAINT IF EXISTS "invitation_organizationId_fkey";
ALTER TABLE IF EXISTS ONLY neon_auth.invitation DROP CONSTRAINT IF EXISTS "invitation_inviterId_fkey";
ALTER TABLE IF EXISTS ONLY neon_auth.account DROP CONSTRAINT IF EXISTS "account_userId_fkey";
DROP INDEX IF EXISTS public."IX_Users_OrganizationId_Email";
DROP INDEX IF EXISTS public."IX_Users_OrganizationId";
DROP INDEX IF EXISTS public."IX_Users_BranchId";
DROP INDEX IF EXISTS public."IX_UserRoles_RoleId";
DROP INDEX IF EXISTS public."IX_Terminals_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_Terminals_OrganizationId";
DROP INDEX IF EXISTS public."IX_Terminals_DeviceId";
DROP INDEX IF EXISTS public."IX_Terminals_BranchId_TerminalNumber";
DROP INDEX IF EXISTS public."IX_Terminal_DeviceId";
DROP INDEX IF EXISTS public."IX_TaxClassifications_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_TaxClassifications_OrganizationId";
DROP INDEX IF EXISTS public."IX_TaxClassifications_BranchId_Code";
DROP INDEX IF EXISTS public."IX_SyncOutbox_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_SyncOutbox_OrganizationId";
DROP INDEX IF EXISTS public."IX_SyncOutbox_BranchId_ProcessedAtUtc";
DROP INDEX IF EXISTS public."IX_SyncOutbox_BranchId_IdempotencyKey";
DROP INDEX IF EXISTS public."IX_SyncInbox_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_SyncInbox_OrganizationId";
DROP INDEX IF EXISTS public."IX_SyncInbox_BranchId_MessageId";
DROP INDEX IF EXISTS public."IX_Roles_OrganizationId_Name";
DROP INDEX IF EXISTS public."IX_Roles_OrganizationId";
DROP INDEX IF EXISTS public."IX_RolePermissions_PermissionId";
DROP INDEX IF EXISTS public."IX_RefreshTokens_UserId";
DROP INDEX IF EXISTS public."IX_RefreshTokens_TokenHash";
DROP INDEX IF EXISTS public."IX_Products_TaxClassificationId";
DROP INDEX IF EXISTS public."IX_Products_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_Products_OrganizationId";
DROP INDEX IF EXISTS public."IX_Products_CategoryId";
DROP INDEX IF EXISTS public."IX_Products_BranchId_Sku";
DROP INDEX IF EXISTS public."IX_ProductVariants_ProductId";
DROP INDEX IF EXISTS public."IX_ProductVariants_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_ProductVariants_OrganizationId";
DROP INDEX IF EXISTS public."IX_Printers_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_Printers_OrganizationId";
DROP INDEX IF EXISTS public."IX_PrintJobs_PrinterId";
DROP INDEX IF EXISTS public."IX_PrintJobs_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_PrintJobs_OrganizationId";
DROP INDEX IF EXISTS public."IX_PrintJobs_BranchId_Status_CreatedAtUtc";
DROP INDEX IF EXISTS public."IX_PrintJobs_BranchId_IdempotencyKey";
DROP INDEX IF EXISTS public."IX_Permissions_Code";
DROP INDEX IF EXISTS public."IX_Payments_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_Payments_OrganizationId";
DROP INDEX IF EXISTS public."IX_Payments_BillId";
DROP INDEX IF EXISTS public."IX_Organizations_Code";
DROP INDEX IF EXISTS public."IX_Orders_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_Orders_OrganizationId";
DROP INDEX IF EXISTS public."IX_Orders_DiningTableId";
DROP INDEX IF EXISTS public."IX_Orders_BranchId_OrderNumber";
DROP INDEX IF EXISTS public."IX_OrderItems_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_OrderItems_OrganizationId";
DROP INDEX IF EXISTS public."IX_OrderItems_OrderId";
DROP INDEX IF EXISTS public."IX_KotTickets_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_KotTickets_OrganizationId";
DROP INDEX IF EXISTS public."IX_KotTickets_BranchId_TicketNumber";
DROP INDEX IF EXISTS public."IX_KotTicketItems_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_KotTicketItems_OrganizationId";
DROP INDEX IF EXISTS public."IX_KotTicketItems_KotTicketId";
DROP INDEX IF EXISTS public."IX_KitchenStations_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_KitchenStations_OrganizationId";
DROP INDEX IF EXISTS public."IX_KitchenStations_DefaultPrinterId1";
DROP INDEX IF EXISTS public."IX_KitchenStations_BranchId_Code";
DROP INDEX IF EXISTS public."IX_InvoiceTemplates_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_InvoiceTemplates_OrganizationId";
DROP INDEX IF EXISTS public."IX_InvoiceTemplates_BranchId_Name_TemplateVersion";
DROP INDEX IF EXISTS public."IX_InvoiceTemplateAssignments_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_InvoiceTemplateAssignments_OrganizationId";
DROP INDEX IF EXISTS public."IX_InvoiceTemplateAssignments_InvoiceTemplateId";
DROP INDEX IF EXISTS public."IX_InvoiceTemplateAssignments_BranchId_OrderType_IsActive";
DROP INDEX IF EXISTS public."IX_Expenses_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_Expenses_OrganizationId";
DROP INDEX IF EXISTS public."IX_DiningTables_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_DiningTables_OrganizationId";
DROP INDEX IF EXISTS public."IX_DiningTables_BranchId_Name";
DROP INDEX IF EXISTS public."IX_Devices_OrganizationId_BranchId_DeviceKey";
DROP INDEX IF EXISTS public."IX_Devices_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_Devices_OrganizationId";
DROP INDEX IF EXISTS public."IX_Devices_BranchId_DeviceKey";
DROP INDEX IF EXISTS public."IX_Categories_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_Categories_OrganizationId";
DROP INDEX IF EXISTS public."IX_Categories_BranchId_Name";
DROP INDEX IF EXISTS public."IX_Branches_OrganizationId_Code";
DROP INDEX IF EXISTS public."IX_Branches_OrganizationId";
DROP INDEX IF EXISTS public."IX_BranchReportingSettings_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_BranchReportingSettings_OrganizationId";
DROP INDEX IF EXISTS public."IX_BranchReportingSettings_BranchId";
DROP INDEX IF EXISTS public."IX_BranchGstSettings_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_BranchGstSettings_OrganizationId";
DROP INDEX IF EXISTS public."IX_BranchGstSettings_BranchId";
DROP INDEX IF EXISTS public."IX_Bills_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_Bills_OrganizationId";
DROP INDEX IF EXISTS public."IX_Bills_BranchId_BillNumber";
DROP INDEX IF EXISTS public."IX_BillItems_OrganizationId_BranchId";
DROP INDEX IF EXISTS public."IX_BillItems_OrganizationId";
DROP INDEX IF EXISTS public."IX_BillItems_BillId";
DROP INDEX IF EXISTS public."IX_AuditLogs_OrganizationId_CreatedAtUtc";
DROP INDEX IF EXISTS public."IX_AuditLogs_OrganizationId_BranchId_CreatedAtUtc";
DROP INDEX IF EXISTS public."IX_AuditLogs_OrganizationId";
DROP INDEX IF EXISTS neon_auth.verification_identifier_idx;
DROP INDEX IF EXISTS neon_auth."session_userId_idx";
DROP INDEX IF EXISTS neon_auth."member_userId_idx";
DROP INDEX IF EXISTS neon_auth."member_organizationId_idx";
DROP INDEX IF EXISTS neon_auth."invitation_organizationId_idx";
DROP INDEX IF EXISTS neon_auth.invitation_email_idx;
DROP INDEX IF EXISTS neon_auth."account_userId_idx";
ALTER TABLE IF EXISTS ONLY public."__EFMigrationsHistory" DROP CONSTRAINT IF EXISTS "PK___EFMigrationsHistory";
ALTER TABLE IF EXISTS ONLY public."Users" DROP CONSTRAINT IF EXISTS "PK_Users";
ALTER TABLE IF EXISTS ONLY public."UserRoles" DROP CONSTRAINT IF EXISTS "PK_UserRoles";
ALTER TABLE IF EXISTS ONLY public."Terminals" DROP CONSTRAINT IF EXISTS "PK_Terminals";
ALTER TABLE IF EXISTS ONLY public."Terminal" DROP CONSTRAINT IF EXISTS "PK_Terminal";
ALTER TABLE IF EXISTS ONLY public."TaxClassifications" DROP CONSTRAINT IF EXISTS "PK_TaxClassifications";
ALTER TABLE IF EXISTS ONLY public."SyncOutbox" DROP CONSTRAINT IF EXISTS "PK_SyncOutbox";
ALTER TABLE IF EXISTS ONLY public."SyncInbox" DROP CONSTRAINT IF EXISTS "PK_SyncInbox";
ALTER TABLE IF EXISTS ONLY public."Roles" DROP CONSTRAINT IF EXISTS "PK_Roles";
ALTER TABLE IF EXISTS ONLY public."RolePermissions" DROP CONSTRAINT IF EXISTS "PK_RolePermissions";
ALTER TABLE IF EXISTS ONLY public."RefreshTokens" DROP CONSTRAINT IF EXISTS "PK_RefreshTokens";
ALTER TABLE IF EXISTS ONLY public."Products" DROP CONSTRAINT IF EXISTS "PK_Products";
ALTER TABLE IF EXISTS ONLY public."ProductVariants" DROP CONSTRAINT IF EXISTS "PK_ProductVariants";
ALTER TABLE IF EXISTS ONLY public."Printers" DROP CONSTRAINT IF EXISTS "PK_Printers";
ALTER TABLE IF EXISTS ONLY public."PrintJobs" DROP CONSTRAINT IF EXISTS "PK_PrintJobs";
ALTER TABLE IF EXISTS ONLY public."Permissions" DROP CONSTRAINT IF EXISTS "PK_Permissions";
ALTER TABLE IF EXISTS ONLY public."Payments" DROP CONSTRAINT IF EXISTS "PK_Payments";
ALTER TABLE IF EXISTS ONLY public."Organizations" DROP CONSTRAINT IF EXISTS "PK_Organizations";
ALTER TABLE IF EXISTS ONLY public."Orders" DROP CONSTRAINT IF EXISTS "PK_Orders";
ALTER TABLE IF EXISTS ONLY public."OrderItems" DROP CONSTRAINT IF EXISTS "PK_OrderItems";
ALTER TABLE IF EXISTS ONLY public."KotTickets" DROP CONSTRAINT IF EXISTS "PK_KotTickets";
ALTER TABLE IF EXISTS ONLY public."KotTicketItems" DROP CONSTRAINT IF EXISTS "PK_KotTicketItems";
ALTER TABLE IF EXISTS ONLY public."KitchenStations" DROP CONSTRAINT IF EXISTS "PK_KitchenStations";
ALTER TABLE IF EXISTS ONLY public."InvoiceTemplates" DROP CONSTRAINT IF EXISTS "PK_InvoiceTemplates";
ALTER TABLE IF EXISTS ONLY public."InvoiceTemplateAssignments" DROP CONSTRAINT IF EXISTS "PK_InvoiceTemplateAssignments";
ALTER TABLE IF EXISTS ONLY public."Expenses" DROP CONSTRAINT IF EXISTS "PK_Expenses";
ALTER TABLE IF EXISTS ONLY public."DiningTables" DROP CONSTRAINT IF EXISTS "PK_DiningTables";
ALTER TABLE IF EXISTS ONLY public."Devices" DROP CONSTRAINT IF EXISTS "PK_Devices";
ALTER TABLE IF EXISTS ONLY public."Categories" DROP CONSTRAINT IF EXISTS "PK_Categories";
ALTER TABLE IF EXISTS ONLY public."Branches" DROP CONSTRAINT IF EXISTS "PK_Branches";
ALTER TABLE IF EXISTS ONLY public."BranchReportingSettings" DROP CONSTRAINT IF EXISTS "PK_BranchReportingSettings";
ALTER TABLE IF EXISTS ONLY public."BranchGstSettings" DROP CONSTRAINT IF EXISTS "PK_BranchGstSettings";
ALTER TABLE IF EXISTS ONLY public."Bills" DROP CONSTRAINT IF EXISTS "PK_Bills";
ALTER TABLE IF EXISTS ONLY public."BillItems" DROP CONSTRAINT IF EXISTS "PK_BillItems";
ALTER TABLE IF EXISTS ONLY public."AuditLogs" DROP CONSTRAINT IF EXISTS "PK_AuditLogs";
ALTER TABLE IF EXISTS ONLY neon_auth.verification DROP CONSTRAINT IF EXISTS verification_pkey;
ALTER TABLE IF EXISTS ONLY neon_auth."user" DROP CONSTRAINT IF EXISTS user_pkey;
ALTER TABLE IF EXISTS ONLY neon_auth."user" DROP CONSTRAINT IF EXISTS user_email_key;
ALTER TABLE IF EXISTS ONLY neon_auth.session DROP CONSTRAINT IF EXISTS session_token_key;
ALTER TABLE IF EXISTS ONLY neon_auth.session DROP CONSTRAINT IF EXISTS session_pkey;
ALTER TABLE IF EXISTS ONLY neon_auth.project_config DROP CONSTRAINT IF EXISTS project_config_pkey;
ALTER TABLE IF EXISTS ONLY neon_auth.project_config DROP CONSTRAINT IF EXISTS project_config_endpoint_id_key;
ALTER TABLE IF EXISTS ONLY neon_auth.organization DROP CONSTRAINT IF EXISTS organization_slug_key;
ALTER TABLE IF EXISTS ONLY neon_auth.organization DROP CONSTRAINT IF EXISTS organization_pkey;
ALTER TABLE IF EXISTS ONLY neon_auth.member DROP CONSTRAINT IF EXISTS member_pkey;
ALTER TABLE IF EXISTS ONLY neon_auth.jwks DROP CONSTRAINT IF EXISTS jwks_pkey;
ALTER TABLE IF EXISTS ONLY neon_auth.invitation DROP CONSTRAINT IF EXISTS invitation_pkey;
ALTER TABLE IF EXISTS ONLY neon_auth.account DROP CONSTRAINT IF EXISTS account_pkey;
DROP TABLE IF EXISTS public."__EFMigrationsHistory";
DROP TABLE IF EXISTS public."Users";
DROP TABLE IF EXISTS public."UserRoles";
DROP TABLE IF EXISTS public."Terminals";
DROP TABLE IF EXISTS public."Terminal";
DROP TABLE IF EXISTS public."TaxClassifications";
DROP TABLE IF EXISTS public."SyncOutbox";
DROP TABLE IF EXISTS public."SyncInbox";
DROP TABLE IF EXISTS public."Roles";
DROP TABLE IF EXISTS public."RolePermissions";
DROP TABLE IF EXISTS public."RefreshTokens";
DROP TABLE IF EXISTS public."Products";
DROP TABLE IF EXISTS public."ProductVariants";
DROP TABLE IF EXISTS public."Printers";
DROP TABLE IF EXISTS public."PrintJobs";
DROP TABLE IF EXISTS public."Permissions";
DROP TABLE IF EXISTS public."Payments";
DROP TABLE IF EXISTS public."Organizations";
DROP TABLE IF EXISTS public."Orders";
DROP TABLE IF EXISTS public."OrderItems";
DROP TABLE IF EXISTS public."KotTickets";
DROP TABLE IF EXISTS public."KotTicketItems";
DROP TABLE IF EXISTS public."KitchenStations";
DROP TABLE IF EXISTS public."InvoiceTemplates";
DROP TABLE IF EXISTS public."InvoiceTemplateAssignments";
DROP TABLE IF EXISTS public."Expenses";
DROP TABLE IF EXISTS public."DiningTables";
DROP TABLE IF EXISTS public."Devices";
DROP TABLE IF EXISTS public."Categories";
DROP TABLE IF EXISTS public."Branches";
DROP TABLE IF EXISTS public."BranchReportingSettings";
DROP TABLE IF EXISTS public."BranchGstSettings";
DROP TABLE IF EXISTS public."Bills";
DROP TABLE IF EXISTS public."BillItems";
DROP TABLE IF EXISTS public."AuditLogs";
DROP TABLE IF EXISTS neon_auth.verification;
DROP TABLE IF EXISTS neon_auth."user";
DROP TABLE IF EXISTS neon_auth.session;
DROP TABLE IF EXISTS neon_auth.project_config;
DROP TABLE IF EXISTS neon_auth.organization;
DROP TABLE IF EXISTS neon_auth.member;
DROP TABLE IF EXISTS neon_auth.jwks;
DROP TABLE IF EXISTS neon_auth.invitation;
DROP TABLE IF EXISTS neon_auth.account;
DROP SCHEMA IF EXISTS neon_auth;
--
-- Name: neon_auth; Type: SCHEMA; Schema: -; Owner: -
--

CREATE SCHEMA neon_auth;


SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: account; Type: TABLE; Schema: neon_auth; Owner: -
--

CREATE TABLE neon_auth.account (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    "accountId" text NOT NULL,
    "providerId" text NOT NULL,
    "userId" uuid NOT NULL,
    "accessToken" text,
    "refreshToken" text,
    "idToken" text,
    "accessTokenExpiresAt" timestamp with time zone,
    "refreshTokenExpiresAt" timestamp with time zone,
    scope text,
    password text,
    "createdAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "updatedAt" timestamp with time zone NOT NULL
);


--
-- Name: invitation; Type: TABLE; Schema: neon_auth; Owner: -
--

CREATE TABLE neon_auth.invitation (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    "organizationId" uuid NOT NULL,
    email text NOT NULL,
    role text,
    status text NOT NULL,
    "expiresAt" timestamp with time zone NOT NULL,
    "createdAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "inviterId" uuid NOT NULL
);


--
-- Name: jwks; Type: TABLE; Schema: neon_auth; Owner: -
--

CREATE TABLE neon_auth.jwks (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    "publicKey" text NOT NULL,
    "privateKey" text NOT NULL,
    "createdAt" timestamp with time zone NOT NULL,
    "expiresAt" timestamp with time zone,
    alg text,
    crv text
);


--
-- Name: member; Type: TABLE; Schema: neon_auth; Owner: -
--

CREATE TABLE neon_auth.member (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    "organizationId" uuid NOT NULL,
    "userId" uuid NOT NULL,
    role text NOT NULL,
    "createdAt" timestamp with time zone NOT NULL
);


--
-- Name: organization; Type: TABLE; Schema: neon_auth; Owner: -
--

CREATE TABLE neon_auth.organization (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    name text NOT NULL,
    slug text NOT NULL,
    logo text,
    "createdAt" timestamp with time zone NOT NULL,
    metadata text
);


--
-- Name: project_config; Type: TABLE; Schema: neon_auth; Owner: -
--

CREATE TABLE neon_auth.project_config (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    name text NOT NULL,
    endpoint_id text NOT NULL,
    created_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    updated_at timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    trusted_origins jsonb NOT NULL,
    social_providers jsonb NOT NULL,
    email_provider jsonb,
    email_and_password jsonb,
    allow_localhost boolean NOT NULL,
    plugin_configs jsonb,
    webhook_config jsonb,
    auth_logs_export_enabled boolean
);


--
-- Name: session; Type: TABLE; Schema: neon_auth; Owner: -
--

CREATE TABLE neon_auth.session (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    "expiresAt" timestamp with time zone NOT NULL,
    token text NOT NULL,
    "createdAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "updatedAt" timestamp with time zone NOT NULL,
    "ipAddress" text,
    "userAgent" text,
    "userId" uuid NOT NULL,
    "impersonatedBy" text,
    "activeOrganizationId" text
);


--
-- Name: user; Type: TABLE; Schema: neon_auth; Owner: -
--

CREATE TABLE neon_auth."user" (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    name text NOT NULL,
    email text NOT NULL,
    "emailVerified" boolean NOT NULL,
    image text,
    "createdAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "updatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    role text,
    banned boolean,
    "banReason" text,
    "banExpires" timestamp with time zone
);


--
-- Name: verification; Type: TABLE; Schema: neon_auth; Owner: -
--

CREATE TABLE neon_auth.verification (
    id uuid DEFAULT gen_random_uuid() NOT NULL,
    identifier text NOT NULL,
    value text NOT NULL,
    "expiresAt" timestamp with time zone NOT NULL,
    "createdAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    "updatedAt" timestamp with time zone DEFAULT CURRENT_TIMESTAMP NOT NULL
);


--
-- Name: AuditLogs; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."AuditLogs" (
    "Id" uuid NOT NULL,
    "BranchId" uuid,
    "UserId" uuid,
    "Action" character varying(100) NOT NULL,
    "EntityType" character varying(100) NOT NULL,
    "EntityId" uuid,
    "DetailsJson" text NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL
);


--
-- Name: BillItems; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."BillItems" (
    "Id" uuid NOT NULL,
    "BillId" uuid NOT NULL,
    "ProductId" uuid NOT NULL,
    "Description" character varying(300) NOT NULL,
    "Quantity" numeric(18,4) NOT NULL,
    "UnitPrice" numeric(18,4) NOT NULL,
    "DiscountAmount" numeric(18,4) NOT NULL,
    "TaxAmount" numeric(18,4) NOT NULL,
    "LineTotal" numeric(18,4) NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL,
    "ProductVariantId" uuid
);


--
-- Name: Bills; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Bills" (
    "Id" uuid NOT NULL,
    "OrderId" uuid,
    "BillNumber" character varying(50) NOT NULL,
    "IsFinalized" boolean NOT NULL,
    "FinalizedAtUtc" timestamp with time zone,
    "Subtotal" numeric(18,4) NOT NULL,
    "DiscountTotal" numeric(18,4) NOT NULL,
    "TaxTotal" numeric(18,4) NOT NULL,
    "GrandTotal" numeric(18,4) NOT NULL,
    "TaxSnapshotJson" text NOT NULL,
    "InvoiceTemplateId" uuid,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL,
    "CashierUserId" uuid,
    "InvoiceTemplateSnapshotJson" text DEFAULT ''::text NOT NULL,
    "InvoiceTemplateVersion" integer,
    "RefundTotal" numeric(18,4) DEFAULT 0.0 NOT NULL,
    "Status" integer DEFAULT 0 NOT NULL,
    "TokenNumber" character varying(20)
);


--
-- Name: BranchGstSettings; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."BranchGstSettings" (
    "Id" uuid NOT NULL,
    "RegistrationStatus" integer NOT NULL,
    "Gstin" character varying(15),
    "TaxRegime" integer NOT NULL,
    "BranchStateCode" character varying(2) NOT NULL,
    "DiscountAllocatesBeforeTax" boolean NOT NULL,
    "DefaultDocumentType" integer NOT NULL,
    "LegalBusinessName" character varying(300) NOT NULL,
    "TradeName" text,
    "RegisteredAddress" text,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: BranchReportingSettings; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."BranchReportingSettings" (
    "Id" uuid NOT NULL,
    "TimeZoneId" character varying(100) NOT NULL,
    "WeekStartsOn" integer NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: Branches; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Branches" (
    "Id" uuid NOT NULL,
    "Name" character varying(200) NOT NULL,
    "Code" character varying(50) NOT NULL,
    "AddressLine1" text,
    "City" text,
    "State" text,
    "PostalCode" text,
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL
);


--
-- Name: Categories; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Categories" (
    "Id" uuid NOT NULL,
    "Name" character varying(200) NOT NULL,
    "SortOrder" integer NOT NULL,
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL,
    "KitchenStationId" uuid,
    "PrinterId" uuid
);


--
-- Name: Devices; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Devices" (
    "Id" uuid NOT NULL,
    "Name" character varying(200) NOT NULL,
    "DeviceKey" character varying(100) NOT NULL,
    "Platform" character varying(50) NOT NULL,
    "IsRegistered" boolean NOT NULL,
    "RegisteredAtUtc" timestamp with time zone,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: DiningTables; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."DiningTables" (
    "Id" uuid NOT NULL,
    "Name" character varying(100) NOT NULL,
    "Capacity" integer NOT NULL,
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: Expenses; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Expenses" (
    "Id" uuid NOT NULL,
    "Category" character varying(100) NOT NULL,
    "Description" character varying(500) NOT NULL,
    "Amount" numeric(18,4) NOT NULL,
    "ExpenseDateUtc" timestamp with time zone NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: InvoiceTemplateAssignments; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."InvoiceTemplateAssignments" (
    "Id" uuid NOT NULL,
    "InvoiceTemplateId" uuid NOT NULL,
    "OrderType" integer,
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: InvoiceTemplates; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."InvoiceTemplates" (
    "Id" uuid NOT NULL,
    "Name" character varying(200) NOT NULL,
    "TemplateVersion" integer NOT NULL,
    "PaperWidthMm" integer NOT NULL,
    "TemplateJson" text NOT NULL,
    "IsDefault" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: KitchenStations; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."KitchenStations" (
    "Id" uuid NOT NULL,
    "Name" character varying(100) NOT NULL,
    "Code" character varying(30) NOT NULL,
    "DefaultPrinterId" uuid,
    "IsActive" boolean NOT NULL,
    "DefaultPrinterId1" uuid,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: KotTicketItems; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."KotTicketItems" (
    "Id" uuid NOT NULL,
    "KotTicketId" uuid NOT NULL,
    "OrderItemId" uuid NOT NULL,
    "ItemName" character varying(200) NOT NULL,
    "Quantity" numeric(18,4) NOT NULL,
    "Notes" text,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL,
    "CategoryId" uuid,
    "IsCancelled" boolean DEFAULT false NOT NULL,
    "IsIncremental" boolean DEFAULT false NOT NULL,
    "ProductId" uuid
);


--
-- Name: KotTickets; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."KotTickets" (
    "Id" uuid NOT NULL,
    "OrderId" uuid NOT NULL,
    "TicketNumber" character varying(50) NOT NULL,
    "IsPrinted" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL,
    "IdempotencyKey" text DEFAULT ''::text NOT NULL,
    "IsIncremental" boolean DEFAULT false NOT NULL,
    "KitchenStationId" uuid,
    "PrintedAtUtc" timestamp with time zone,
    "PrinterId" uuid,
    "Status" integer DEFAULT 0 NOT NULL
);


--
-- Name: OrderItems; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."OrderItems" (
    "Id" uuid NOT NULL,
    "OrderId" uuid NOT NULL,
    "ProductId" uuid NOT NULL,
    "ProductVariantId" uuid,
    "ProductName" character varying(200) NOT NULL,
    "Quantity" numeric(18,4) NOT NULL,
    "UnitPrice" numeric(18,4) NOT NULL,
    "LineTotal" numeric(18,4) NOT NULL,
    "Notes" text,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: Orders; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Orders" (
    "Id" uuid NOT NULL,
    "OrderNumber" character varying(50) NOT NULL,
    "OrderType" integer NOT NULL,
    "Status" integer NOT NULL,
    "DiningTableId" uuid,
    "TerminalId" uuid,
    "TokenNumber" text,
    "UserId" uuid,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: Organizations; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Organizations" (
    "Id" uuid NOT NULL,
    "Name" character varying(200) NOT NULL,
    "Code" character varying(50) NOT NULL,
    "Gstin" character varying(20),
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL
);


--
-- Name: Payments; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Payments" (
    "Id" uuid NOT NULL,
    "BillId" uuid NOT NULL,
    "Method" integer NOT NULL,
    "Amount" numeric(18,4) NOT NULL,
    "Reference" text,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL,
    "EntryType" integer DEFAULT 0 NOT NULL,
    "RecordedAtUtc" timestamp with time zone
);


--
-- Name: Permissions; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Permissions" (
    "Id" uuid NOT NULL,
    "Code" character varying(100) NOT NULL,
    "Name" character varying(200) NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL
);


--
-- Name: PrintJobs; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."PrintJobs" (
    "Id" uuid NOT NULL,
    "PrinterId" uuid NOT NULL,
    "JobType" integer NOT NULL,
    "Status" integer NOT NULL,
    "PayloadJson" text NOT NULL,
    "IdempotencyKey" character varying(120) NOT NULL,
    "AttemptCount" integer NOT NULL,
    "MaxAttempts" integer NOT NULL,
    "LastError" text,
    "StartedAtUtc" timestamp with time zone,
    "CompletedAtUtc" timestamp with time zone,
    "KotTicketId" uuid,
    "BillId" uuid,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: Printers; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Printers" (
    "Id" uuid NOT NULL,
    "Name" character varying(100) NOT NULL,
    "ConnectionType" integer NOT NULL,
    "Address" character varying(300) NOT NULL,
    "PaperWidthMm" integer NOT NULL,
    "IsBillingPrinter" boolean NOT NULL,
    "IsKitchenPrinter" boolean NOT NULL,
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL,
    "KitchenStationId" uuid,
    "LastStatus" text,
    "LastStatusAtUtc" timestamp with time zone,
    "OpenCashDrawerOnReceipt" boolean DEFAULT false NOT NULL,
    "SupportsCashDrawer" boolean DEFAULT false NOT NULL
);


--
-- Name: ProductVariants; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."ProductVariants" (
    "Id" uuid NOT NULL,
    "ProductId" uuid NOT NULL,
    "Name" character varying(200) NOT NULL,
    "PriceDelta" numeric(18,4) NOT NULL,
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: Products; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Products" (
    "Id" uuid NOT NULL,
    "CategoryId" uuid NOT NULL,
    "TaxClassificationId" uuid,
    "Name" character varying(200) NOT NULL,
    "Sku" text,
    "HsnSac" text,
    "BasePrice" numeric(18,4) NOT NULL,
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL,
    "DineInBasePrice" numeric(18,4) DEFAULT 0.0 NOT NULL,
    "TakeawayBasePrice" numeric(18,4) DEFAULT 0.0 NOT NULL,
    "UnitCost" numeric(18,4) DEFAULT 0.0 NOT NULL
);


--
-- Name: RefreshTokens; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."RefreshTokens" (
    "Id" uuid NOT NULL,
    "UserId" uuid NOT NULL,
    "TokenHash" character varying(128) NOT NULL,
    "ExpiresAtUtc" timestamp with time zone NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "RevokedAtUtc" timestamp with time zone,
    "ReplacedByTokenHash" text
);


--
-- Name: RolePermissions; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."RolePermissions" (
    "RoleId" uuid NOT NULL,
    "PermissionId" uuid NOT NULL
);


--
-- Name: Roles; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Roles" (
    "Id" uuid NOT NULL,
    "Name" character varying(100) NOT NULL,
    "Description" text,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL
);


--
-- Name: SyncInbox; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."SyncInbox" (
    "Id" uuid NOT NULL,
    "MessageId" character varying(100) NOT NULL,
    "Source" character varying(100) NOT NULL,
    "PayloadJson" text NOT NULL,
    "ReceivedAtUtc" timestamp with time zone NOT NULL,
    "ProcessedAtUtc" timestamp with time zone,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: SyncOutbox; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."SyncOutbox" (
    "Id" uuid NOT NULL,
    "AggregateType" character varying(100) NOT NULL,
    "AggregateId" uuid NOT NULL,
    "EventType" character varying(100) NOT NULL,
    "PayloadJson" text NOT NULL,
    "IdempotencyKey" character varying(100) NOT NULL,
    "ProcessedAtUtc" timestamp with time zone,
    "AttemptCount" integer NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: TaxClassifications; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."TaxClassifications" (
    "Id" uuid NOT NULL,
    "Code" character varying(50) NOT NULL,
    "Name" text NOT NULL,
    "CgstRate" numeric(18,6) NOT NULL,
    "SgstRate" numeric(18,6) NOT NULL,
    "IgstRate" numeric(18,6) NOT NULL,
    "CessRate" numeric(18,6) NOT NULL,
    "IsInclusive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL,
    "DefaultHsnSac" character varying(20),
    "IsLegalClassificationLocked" boolean DEFAULT false NOT NULL,
    "SupplyCategory" integer DEFAULT 0 NOT NULL
);


--
-- Name: Terminal; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Terminal" (
    "Id" uuid NOT NULL,
    "DeviceId" uuid,
    "Name" text NOT NULL,
    "TerminalNumber" text NOT NULL,
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: Terminals; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Terminals" (
    "Id" uuid NOT NULL,
    "DeviceId" uuid,
    "Name" character varying(100) NOT NULL,
    "TerminalNumber" character varying(50) NOT NULL,
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL,
    "BranchId" uuid NOT NULL
);


--
-- Name: UserRoles; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."UserRoles" (
    "UserId" uuid NOT NULL,
    "RoleId" uuid NOT NULL
);


--
-- Name: Users; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Users" (
    "Id" uuid NOT NULL,
    "BranchId" uuid,
    "Email" character varying(320) NOT NULL,
    "DisplayName" character varying(200) NOT NULL,
    "PasswordHash" character varying(500) NOT NULL,
    "IsActive" boolean NOT NULL,
    "CreatedAtUtc" timestamp with time zone NOT NULL,
    "UpdatedAtUtc" timestamp with time zone NOT NULL,
    "Version" bigint NOT NULL,
    "SyncStatus" integer NOT NULL,
    "OrganizationId" uuid NOT NULL
);


--
-- Name: __EFMigrationsHistory; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL
);


--
-- Data for Name: account; Type: TABLE DATA; Schema: neon_auth; Owner: -
--

COPY neon_auth.account (id, "accountId", "providerId", "userId", "accessToken", "refreshToken", "idToken", "accessTokenExpiresAt", "refreshTokenExpiresAt", scope, password, "createdAt", "updatedAt") FROM stdin;
\.


--
-- Data for Name: invitation; Type: TABLE DATA; Schema: neon_auth; Owner: -
--

COPY neon_auth.invitation (id, "organizationId", email, role, status, "expiresAt", "createdAt", "inviterId") FROM stdin;
\.


--
-- Data for Name: jwks; Type: TABLE DATA; Schema: neon_auth; Owner: -
--

COPY neon_auth.jwks (id, "publicKey", "privateKey", "createdAt", "expiresAt", alg, crv) FROM stdin;
\.


--
-- Data for Name: member; Type: TABLE DATA; Schema: neon_auth; Owner: -
--

COPY neon_auth.member (id, "organizationId", "userId", role, "createdAt") FROM stdin;
\.


--
-- Data for Name: organization; Type: TABLE DATA; Schema: neon_auth; Owner: -
--

COPY neon_auth.organization (id, name, slug, logo, "createdAt", metadata) FROM stdin;
\.


--
-- Data for Name: project_config; Type: TABLE DATA; Schema: neon_auth; Owner: -
--

COPY neon_auth.project_config (id, name, endpoint_id, created_at, updated_at, trusted_origins, social_providers, email_provider, email_and_password, allow_localhost, plugin_configs, webhook_config, auth_logs_export_enabled) FROM stdin;
9f148163-4608-48eb-86e0-212e3b5eb296	POS	ep-twilight-thunder-avbcr386	2026-12-12 10:07:38.911+00	2026-12-12 10:07:38.911+00	[]	[{"id": "google", "isShared": true}]	{"type": "shared"}	{"enabled": true, "disableSignUp": false, "emailVerificationMethod": "otp", "requireEmailVerification": false, "autoSignInAfterVerification": true, "revokeSessionsOnPasswordReset": false, "sendVerificationEmailOnSignIn": false, "sendVerificationEmailOnSignUp": false}	t	{"magicLink": {"config": {"expiresIn": 5, "disableSignUp": false}, "enabled": false}, "phoneNumber": {"config": {"otp_expires_in": 300}, "enabled": false}, "organization": {"config": {"creatorRole": "owner", "membershipLimit": 100, "organizationLimit": 10, "sendInvitationEmail": false}, "enabled": true}, "oauthProvider": {"config": {"mcp": {"resource": "", "dynamicRegistration": false, "clientIdMetadataDocuments": true}, "loginPage": "", "resources": [], "consentPage": ""}, "enabled": false}}	{"enabled": false, "enabledEvents": [], "timeoutSeconds": 5}	t
\.


--
-- Data for Name: session; Type: TABLE DATA; Schema: neon_auth; Owner: -
--

COPY neon_auth.session (id, "expiresAt", token, "createdAt", "updatedAt", "ipAddress", "userAgent", "userId", "impersonatedBy", "activeOrganizationId") FROM stdin;
\.


--
-- Data for Name: user; Type: TABLE DATA; Schema: neon_auth; Owner: -
--

COPY neon_auth."user" (id, name, email, "emailVerified", image, "createdAt", "updatedAt", role, banned, "banReason", "banExpires") FROM stdin;
\.


--
-- Data for Name: verification; Type: TABLE DATA; Schema: neon_auth; Owner: -
--

COPY neon_auth.verification (id, identifier, value, "expiresAt", "createdAt", "updatedAt") FROM stdin;
\.


--
-- Data for Name: AuditLogs; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."AuditLogs" ("Id", "BranchId", "UserId", "Action", "EntityType", "EntityId", "DetailsJson", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId") FROM stdin;
\.


--
-- Data for Name: BillItems; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."BillItems" ("Id", "BillId", "ProductId", "Description", "Quantity", "UnitPrice", "DiscountAmount", "TaxAmount", "LineTotal", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId", "ProductVariantId") FROM stdin;
01a288d6-681b-73d0-8b92-1119f44c82e6	e1fae0f4-46fe-42a1-ad06-ab5412319547	011f0167-3803-4f22-b383-89130aa24a9d	Chicken Fry Pulav Mini	1.0000	170.0000	0.0000	8.5000	178.5000	2026-12-18 11:08:02.492353+00	2026-12-18 11:08:02.492353+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a288d6-682d-77d3-8413-c2cbac01db01	e1fae0f4-46fe-42a1-ad06-ab5412319547	00a33207-3584-4f81-b0b9-930b4f351e9a	Chicken Layer Kodi Pulav Full	1.0000	260.0000	0.0000	13.0000	273.0000	2026-12-18 11:08:02.492353+00	2026-12-18 11:08:02.492353+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a288d6-682d-7e02-b533-4e402b6c5444	e1fae0f4-46fe-42a1-ad06-ab5412319547	6bab5319-c136-461e-a0bd-ddb0d7eb4a67	Chicken Layer Kodi Pulav Half	1.0000	160.0000	0.0000	8.0000	168.0000	2026-12-18 11:08:02.492353+00	2026-12-18 11:08:02.492353+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a289d5-ff72-78f1-98c2-b705dfa19804	4a636ad1-4caf-41a2-9093-734a4af12397	81ff6084-c1c6-4eb3-849b-b7a78d9ecb6b	Chicken Fry Pulav Large	2.0000	270.0000	0.0000	27.0000	567.0000	2026-12-18 15:47:12.926389+00	2026-12-18 15:47:12.926389+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a289d7-d68b-76cb-868a-7e93c805d5cb	05f31a41-f481-4190-9fb1-9e2de4d269a3	81ff6084-c1c6-4eb3-849b-b7a78d9ecb6b	Chicken Fry Pulav Large	1.0000	270.0000	0.0000	13.5000	283.5000	2026-12-18 15:49:13.483773+00	2026-12-18 15:49:13.483773+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a289d7-d68b-7b57-b7f9-afa76eb7d3e0	05f31a41-f481-4190-9fb1-9e2de4d269a3	011f0167-3803-4f22-b383-89130aa24a9d	Chicken Fry Pulav Mini	1.0000	170.0000	0.0000	8.5000	178.5000	2026-12-18 15:49:13.483773+00	2026-12-18 15:49:13.483773+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a289d7-d68b-7c28-82a5-0f4ed45662b7	05f31a41-f481-4190-9fb1-9e2de4d269a3	00a33207-3584-4f81-b0b9-930b4f351e9a	Chicken Layer Kodi Pulav Full	1.0000	260.0000	0.0000	13.0000	273.0000	2026-12-18 15:49:13.483773+00	2026-12-18 15:49:13.483773+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a298b9-23e7-70fa-ad42-7ae95c385f9a	b5a988b6-9d20-4895-a36f-ed7cb4902892	011f0167-3803-4f22-b383-89130aa24a9d	Chicken Fry Pulav Mini	1.0000	170.0000	0.0000	8.5000	178.5000	2026-12-21 13:09:59.966183+00	2026-12-21 13:09:59.966183+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a298b9-2404-72ea-8c8f-9618f94ffcc6	b5a988b6-9d20-4895-a36f-ed7cb4902892	00a33207-3584-4f81-b0b9-930b4f351e9a	Chicken Layer Kodi Pulav Full	1.0000	260.0000	0.0000	13.0000	273.0000	2026-12-21 13:09:59.966183+00	2026-12-21 13:09:59.966183+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a298b9-2404-7ffe-aeab-5e6133a88003	b5a988b6-9d20-4895-a36f-ed7cb4902892	6bab5319-c136-461e-a0bd-ddb0d7eb4a67	Chicken Layer Kodi Pulav Half	1.0000	160.0000	0.0000	8.0000	168.0000	2026-12-21 13:09:59.966183+00	2026-12-21 13:09:59.966183+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a1ef-6c89-7da5-82c0-01b449c701c4	d9121363-2562-44c8-9f5a-60fcf68bc257	8b1e56d2-a405-4350-a0af-3cfe09320875	Chicken rayalaseema	1.0000	280.0000	0.0000	14.0000	294.0000	2026-12-23 08:05:52.440166+00	2026-12-23 08:05:52.440166+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a1ef-6ca0-7335-b2b9-a9ef04e7b625	d9121363-2562-44c8-9f5a-60fcf68bc257	9891929f-35fd-453b-ae59-437ddc48f4a2	chicken wings wet	1.0000	200.0000	0.0000	10.0000	210.0000	2026-12-23 08:05:52.440166+00	2026-12-23 08:05:52.440166+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a1ef-6ca0-76f4-931c-464012cb3e50	d9121363-2562-44c8-9f5a-60fcf68bc257	6db8ed4d-9cf5-41d2-b44e-f5c0c400395a	chicken wings dry	1.0000	150.0000	0.0000	7.5000	157.5000	2026-12-23 08:05:52.440166+00	2026-12-23 08:05:52.440166+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a1f0-8554-7736-af00-a6952d106460	317a9ded-be76-446f-9846-6895b69831c4	b984f4ee-69e5-4e77-ad09-83ce962c46be	apollo fish	1.0000	270.0000	0.0000	13.5000	283.5000	2026-12-23 08:07:04.276876+00	2026-12-23 08:07:04.276876+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a1f0-8554-7b79-9902-9f47ae82aec3	317a9ded-be76-446f-9846-6895b69831c4	0f65f229-d48d-415c-9b5b-090f2b5e9aa3	Chicken 65	1.0000	260.0000	0.0000	13.0000	273.0000	2026-12-23 08:07:04.276876+00	2026-12-23 08:07:04.276876+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a1f0-8554-7e3a-b938-1009de5248c7	317a9ded-be76-446f-9846-6895b69831c4	59685200-9079-44b6-ba47-3fbd51ec88f2	CHICKEN FRY	1.0000	200.0000	0.0000	10.0000	210.0000	2026-12-23 08:07:04.276876+00	2026-12-23 08:07:04.276876+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a226-6545-76dc-8f60-a58e4cb9328e	ba5c6fda-eb23-4140-8af7-18ad0633b8d0	6041ed43-f9af-4890-8b3a-4d443a036547	dupudu pothu pulav full	1.0000	420.0000	0.0000	21.0000	441.0000	2026-12-23 09:05:55.055932+00	2026-12-23 09:05:55.055932+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a226-655b-7df1-bb12-824894600a3b	ba5c6fda-eb23-4140-8af7-18ad0633b8d0	8728295b-7cb3-47b5-98ba-5dc163b999b8	Water Bottle 1 Ltr	1.0000	20.0000	0.0000	1.0000	21.0000	2026-12-23 09:05:55.055932+00	2026-12-23 09:05:55.055932+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a228-9b46-77da-8108-cbe6216db726	55bc9c02-420d-492c-9fd9-e45a7fe4490e	6f240d85-0805-4ed9-a02a-6d6b6ecdaba5	chicken dum biryani full	1.0000	340.0000	0.0000	17.0000	357.0000	2026-12-23 09:08:19.910649+00	2026-12-23 09:08:19.910649+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a22a-6089-7cd3-aa59-c3b8dfec50c9	4d456804-ede9-444c-ac07-7ddf0737a119	011f0167-3803-4f22-b383-89130aa24a9d	Chicken Fry Pulav Mini	1.0000	170.0000	0.0000	8.5000	178.5000	2026-12-23 09:10:15.946298+00	2026-12-23 09:10:15.946298+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a22f-2d17-7194-885c-c8d21bc9190e	4b274e3f-01c5-4c94-b421-84ca36b06d40	a0f6ff97-6c5d-41d6-a07b-cb82a2cdfa02	Thumps Up 300 ml	1.0000	25.0000	0.0000	1.2600	26.2600	2026-12-23 09:15:30.455776+00	2026-12-23 09:15:30.455776+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a22f-2d17-751e-a7b2-ad00516b79cf	4b274e3f-01c5-4c94-b421-84ca36b06d40	ba0c6a3a-e5d5-4910-a3ad-9d34976f8dff	chittimutyala pulav full	1.0000	300.0000	0.0000	15.0000	315.0000	2026-12-23 09:15:30.455776+00	2026-12-23 09:15:30.455776+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a22f-2d17-76cf-9470-b1ef2894a4b4	4b274e3f-01c5-4c94-b421-84ca36b06d40	b733579e-5324-4882-8176-142917ac54fb	Water Bottle Half Ltr	1.0000	10.0000	0.0000	0.5000	10.5000	2026-12-23 09:15:30.455776+00	2026-12-23 09:15:30.455776+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a232-29a7-73b5-94c3-c0472ce3b442	0f279196-8d83-449c-a9cc-fd358dbf1c1d	81ff6084-c1c6-4eb3-849b-b7a78d9ecb6b	Chicken Fry Pulav Large	1.0000	270.0000	0.0000	13.5000	283.5000	2026-12-23 09:18:46.183887+00	2026-12-23 09:18:46.183887+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a232-29a7-7d98-adf3-56864a855acf	0f279196-8d83-449c-a9cc-fd358dbf1c1d	8728295b-7cb3-47b5-98ba-5dc163b999b8	Water Bottle 1 Ltr	1.0000	20.0000	0.0000	1.0000	21.0000	2026-12-23 09:18:46.183887+00	2026-12-23 09:18:46.183887+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a233-5b29-7944-99fd-2972d55f489f	d94c219b-3e12-4c12-a347-87dc67312767	a0f6ff97-6c5d-41d6-a07b-cb82a2cdfa02	Thumps Up 300 ml	1.0000	25.0000	0.0000	1.2600	26.2600	2026-12-23 09:20:04.393978+00	2026-12-23 09:20:04.393978+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a233-5b29-7d4e-a0e7-776b7ec9d603	d94c219b-3e12-4c12-a347-87dc67312767	ba0c6a3a-e5d5-4910-a3ad-9d34976f8dff	chittimutyala pulav full	1.0000	320.0000	0.0000	16.0000	336.0000	2026-12-23 09:20:04.393978+00	2026-12-23 09:20:04.393978+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a233-abd6-71de-9b82-67b2b162b8d8	1ed2c944-1f7a-4bdd-96e5-dbdeb5428ffe	a0f6ff97-6c5d-41d6-a07b-cb82a2cdfa02	Thumps Up 300 ml	1.0000	25.0000	0.0000	1.2600	26.2600	2026-12-23 09:20:25.046864+00	2026-12-23 09:20:25.046864+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a233-abd6-777c-b8b6-2adb67813f16	1ed2c944-1f7a-4bdd-96e5-dbdeb5428ffe	6041ed43-f9af-4890-8b3a-4d443a036547	dupudu pothu pulav full	1.0000	440.0000	0.0000	22.0000	462.0000	2026-12-23 09:20:25.046864+00	2026-12-23 09:20:25.046864+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a246-b732-7313-a17d-9412bed43b45	4c219d35-698b-4963-8826-1f2716edb312	011f0167-3803-4f22-b383-89130aa24a9d	Chicken Fry Pulav Mini	1.0000	180.0000	0.0000	9.0000	189.0000	2026-12-23 09:41:13.185149+00	2026-12-23 09:41:13.185149+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a246-b74c-7280-b9da-3d3af79b09db	4c219d35-698b-4963-8826-1f2716edb312	8728295b-7cb3-47b5-98ba-5dc163b999b8	Water Bottle 1 Ltr	1.0000	20.0000	0.0000	1.0000	21.0000	2026-12-23 09:41:13.185149+00	2026-12-23 09:41:13.185149+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a247-7444-7637-bc3b-68c5f84bf409	034322f4-7617-45af-9ff8-4278f4feab65	011f0167-3803-4f22-b383-89130aa24a9d	Chicken Fry Pulav Mini	1.0000	180.0000	0.0000	9.0000	189.0000	2026-12-23 09:42:01.541202+00	2026-12-23 09:42:01.541202+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a248-020d-7113-b551-e2f538de5910	fd46288d-00ac-48f7-beb3-b1cbb8dd5a7c	c22f9ad7-6a8f-4888-a949-a247589d35fe	chicken dum biryani half	1.0000	240.0000	0.0000	12.0000	252.0000	2026-12-23 09:42:37.838609+00	2026-12-23 09:42:37.838609+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a248-020e-73fe-b08d-070ba059dbf0	fd46288d-00ac-48f7-beb3-b1cbb8dd5a7c	ba0c6a3a-e5d5-4910-a3ad-9d34976f8dff	chittimutyala pulav full	1.0000	320.0000	0.0000	16.0000	336.0000	2026-12-23 09:42:37.838609+00	2026-12-23 09:42:37.838609+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a248-020e-7426-a3b4-d02112f82735	fd46288d-00ac-48f7-beb3-b1cbb8dd5a7c	8728295b-7cb3-47b5-98ba-5dc163b999b8	Water Bottle 1 Ltr	1.0000	20.0000	0.0000	1.0000	21.0000	2026-12-23 09:42:37.838609+00	2026-12-23 09:42:37.838609+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a73a-8edc-7f17-8caa-50fa9e12961f	9526626b-725f-46d2-b73d-360854ccb370	aac1454e-211a-4b7e-8d80-907d43223e82	Pepsi	1.0000	20.0000	0.0000	1.0000	21.0000	2026-12-24 08:46:02.49276+00	2026-12-24 08:46:02.49276+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a807-8d31-7714-9f9d-4e3dbb47d6a2	3ef80afa-6919-41e1-8410-a4e81b1f669b	81ff6084-c1c6-4eb3-849b-b7a78d9ecb6b	Chicken Fry Pulav Large	1.0000	270.0000	0.0000	13.5000	283.5000	2026-12-24 12:29:56.960959+00	2026-12-24 12:29:56.960959+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a81d-4a1a-7a52-9ddd-e930cd327143	85f80d39-b2ba-4ed2-b2e8-9d71f6da964d	6f240d85-0805-4ed9-a02a-6d6b6ecdaba5	chicken dum biryani full	1.0000	320.0000	0.0000	16.0000	336.0000	2026-12-24 12:53:41.531408+00	2026-12-24 12:53:41.531408+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
01a2a81d-4a1b-76e8-9ec8-c9985f6d3413	85f80d39-b2ba-4ed2-b2e8-9d71f6da964d	c22f9ad7-6a8f-4888-a949-a247589d35fe	chicken dum biryani half	1.0000	220.0000	0.0000	11.0000	231.0000	2026-12-24 12:53:41.531408+00	2026-12-24 12:53:41.531408+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N
\.


--
-- Data for Name: Bills; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Bills" ("Id", "OrderId", "BillNumber", "IsFinalized", "FinalizedAtUtc", "Subtotal", "DiscountTotal", "TaxTotal", "GrandTotal", "TaxSnapshotJson", "InvoiceTemplateId", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId", "CashierUserId", "InvoiceTemplateSnapshotJson", "InvoiceTemplateVersion", "RefundTotal", "Status", "TokenNumber") FROM stdin;
e1fae0f4-46fe-42a1-ad06-ab5412319547	\N	BL261218-0020	t	2026-12-18 11:08:02.163014+00	590.0000	0.0000	29.5000	619.5000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-18T11:08:01.5914001+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":590.0,"discountTotal":0,"taxableValueTotal":590.0,"cgstTotal":14.75,"sgstTotal":14.75,"igstTotal":0,"cessTotal":0,"taxTotal":29.50,"grandTotal":619.50,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"528aeb28-7af6-4312-b0b9-0b9d2debacd5","productId":"011f0167-3803-4f22-b383-89130aa24a9d","productName":"Chicken Fry Pulav Mini","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":170.0,"grossAmount":170.0,"discountShare":0,"taxableValue":170.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":4.25,"sgstAmount":4.25,"igstAmount":0,"cessAmount":0,"lineTaxTotal":8.50,"lineTotal":178.50},{"lineId":"d8b64601-caad-4a6d-b5f3-fe80fff53d61","productId":"00a33207-3584-4f81-b0b9-930b4f351e9a","productName":"Chicken Layer Kodi Pulav Full","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":260.0,"grossAmount":260.0,"discountShare":0,"taxableValue":260.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":6.50,"sgstAmount":6.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":13.00,"lineTotal":273.00},{"lineId":"a826dbe2-1a88-48fa-aecd-6e37ac1f0903","productId":"6bab5319-c136-461e-a0bd-ddb0d7eb4a67","productName":"Chicken Layer Kodi Pulav Half","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":160.0,"grossAmount":160.0,"discountShare":0,"taxableValue":160.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":4.00,"sgstAmount":4.00,"igstAmount":0,"cessAmount":0,"lineTaxTotal":8.00,"lineTotal":168.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-18 11:08:02.492353+00	2026-12-18 11:08:02.492353+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T020
4a636ad1-4caf-41a2-9093-734a4af12397	\N	BL261218-0002	t	2026-12-18 15:47:12.529573+00	540.0000	0.0000	27.0000	567.0000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-18T15:47:11.8220041+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":540.0,"discountTotal":0,"taxableValueTotal":540.0,"cgstTotal":13.50,"sgstTotal":13.50,"igstTotal":0,"cessTotal":0,"taxTotal":27.00,"grandTotal":567.00,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"460ecd73-cfbd-43f1-aa68-5184f1f8b8c1","productId":"81ff6084-c1c6-4eb3-849b-b7a78d9ecb6b","productName":"Chicken Fry Pulav Large","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":2,"unitPrice":270.0,"grossAmount":540.0,"discountShare":0,"taxableValue":540.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":13.50,"sgstAmount":13.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":27.00,"lineTotal":567.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-18 15:47:12.926389+00	2026-12-18 15:47:12.926389+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T002
05f31a41-f481-4190-9fb1-9e2de4d269a3	\N	BL261218-0003	t	2026-12-18 15:49:13.177911+00	700.0000	0.0000	35.0000	735.0000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-18T15:49:12.4867601+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":700.0,"discountTotal":0,"taxableValueTotal":700.0,"cgstTotal":17.50,"sgstTotal":17.50,"igstTotal":0,"cessTotal":0,"taxTotal":35.00,"grandTotal":735.00,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"1ce23e6a-dc18-4491-abd6-09e9006e524a","productId":"00a33207-3584-4f81-b0b9-930b4f351e9a","productName":"Chicken Layer Kodi Pulav Full","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":260.0,"grossAmount":260.0,"discountShare":0,"taxableValue":260.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":6.50,"sgstAmount":6.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":13.00,"lineTotal":273.00},{"lineId":"5afc831d-ced4-48f7-b1a0-5d0d64993e90","productId":"011f0167-3803-4f22-b383-89130aa24a9d","productName":"Chicken Fry Pulav Mini","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":170.0,"grossAmount":170.0,"discountShare":0,"taxableValue":170.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":4.25,"sgstAmount":4.25,"igstAmount":0,"cessAmount":0,"lineTaxTotal":8.50,"lineTotal":178.50},{"lineId":"7109c9cd-14ff-47c9-95af-315849c483c5","productId":"81ff6084-c1c6-4eb3-849b-b7a78d9ecb6b","productName":"Chicken Fry Pulav Large","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":270.0,"grossAmount":270.0,"discountShare":0,"taxableValue":270.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":6.75,"sgstAmount":6.75,"igstAmount":0,"cessAmount":0,"lineTaxTotal":13.50,"lineTotal":283.50}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-18 15:49:13.483773+00	2026-12-18 15:49:13.483773+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T003
b5a988b6-9d20-4895-a36f-ed7cb4902892	\N	BL261221-0001	t	2026-12-21 13:09:59.570802+00	590.0000	0.0000	29.5000	619.5000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-21T13:09:58.9242037+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":590.0,"discountTotal":0,"taxableValueTotal":590.0,"cgstTotal":14.75,"sgstTotal":14.75,"igstTotal":0,"cessTotal":0,"taxTotal":29.50,"grandTotal":619.50,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"44d67848-0bda-4e8e-b023-e1120d6f5bda","productId":"011f0167-3803-4f22-b383-89130aa24a9d","productName":"Chicken Fry Pulav Mini","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":170.0,"grossAmount":170.0,"discountShare":0,"taxableValue":170.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":4.25,"sgstAmount":4.25,"igstAmount":0,"cessAmount":0,"lineTaxTotal":8.50,"lineTotal":178.50},{"lineId":"5b7f7547-dc15-46b9-8805-1a117c737f51","productId":"00a33207-3584-4f81-b0b9-930b4f351e9a","productName":"Chicken Layer Kodi Pulav Full","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":260.0,"grossAmount":260.0,"discountShare":0,"taxableValue":260.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":6.50,"sgstAmount":6.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":13.00,"lineTotal":273.00},{"lineId":"a3f8e167-dfb9-4b80-b317-7da702f061ca","productId":"6bab5319-c136-461e-a0bd-ddb0d7eb4a67","productName":"Chicken Layer Kodi Pulav Half","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":160.0,"grossAmount":160.0,"discountShare":0,"taxableValue":160.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":4.00,"sgstAmount":4.00,"igstAmount":0,"cessAmount":0,"lineTaxTotal":8.00,"lineTotal":168.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-21 13:09:59.966183+00	2026-12-21 13:09:59.966183+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T001
d9121363-2562-44c8-9f5a-60fcf68bc257	\N	BL261223-0003	t	2026-12-23 08:05:52.075384+00	630.0000	0.0000	31.5000	661.5000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T08:05:51.4661548+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":630.0,"discountTotal":0,"taxableValueTotal":630.0,"cgstTotal":15.75,"sgstTotal":15.75,"igstTotal":0,"cessTotal":0,"taxTotal":31.50,"grandTotal":661.50,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"ba19f274-b43b-456b-8c31-a87b7244eeb9","productId":"8b1e56d2-a405-4350-a0af-3cfe09320875","productName":"Chicken rayalaseema","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":280.0,"grossAmount":280.0,"discountShare":0,"taxableValue":280.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":7.00,"sgstAmount":7.00,"igstAmount":0,"cessAmount":0,"lineTaxTotal":14.00,"lineTotal":294.00},{"lineId":"9a8337f8-8846-4d71-a9fa-30cc8335363c","productId":"6db8ed4d-9cf5-41d2-b44e-f5c0c400395a","productName":"chicken wings dry","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":150.0,"grossAmount":150.0,"discountShare":0,"taxableValue":150.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":3.75,"sgstAmount":3.75,"igstAmount":0,"cessAmount":0,"lineTaxTotal":7.50,"lineTotal":157.50},{"lineId":"133ce4a5-91c3-4403-afc7-be48f016d50d","productId":"9891929f-35fd-453b-ae59-437ddc48f4a2","productName":"chicken wings wet","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":200.0,"grossAmount":200.0,"discountShare":0,"taxableValue":200.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":5.00,"sgstAmount":5.00,"igstAmount":0,"cessAmount":0,"lineTaxTotal":10.00,"lineTotal":210.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 08:05:52.440166+00	2026-12-23 08:05:52.440166+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T003
317a9ded-be76-446f-9846-6895b69831c4	\N	BL261223-0004	t	2026-12-23 08:07:04.011286+00	730.0000	0.0000	36.5000	766.5000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T08:07:03.4991797+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":730.0,"discountTotal":0,"taxableValueTotal":730.0,"cgstTotal":18.25,"sgstTotal":18.25,"igstTotal":0,"cessTotal":0,"taxTotal":36.50,"grandTotal":766.50,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"19719275-5680-40d5-b2d2-bb2469b6c83a","productId":"b984f4ee-69e5-4e77-ad09-83ce962c46be","productName":"apollo fish","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":270.0,"grossAmount":270.0,"discountShare":0,"taxableValue":270.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":6.75,"sgstAmount":6.75,"igstAmount":0,"cessAmount":0,"lineTaxTotal":13.50,"lineTotal":283.50},{"lineId":"f3456ed3-a579-414e-b713-6d42748bd2d3","productId":"0f65f229-d48d-415c-9b5b-090f2b5e9aa3","productName":"Chicken 65","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":260.0,"grossAmount":260.0,"discountShare":0,"taxableValue":260.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":6.50,"sgstAmount":6.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":13.00,"lineTotal":273.00},{"lineId":"cc691407-dec6-4085-906c-8593dd6cd075","productId":"59685200-9079-44b6-ba47-3fbd51ec88f2","productName":"CHICKEN FRY","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":200.0,"grossAmount":200.0,"discountShare":0,"taxableValue":200.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":5.00,"sgstAmount":5.00,"igstAmount":0,"cessAmount":0,"lineTaxTotal":10.00,"lineTotal":210.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 08:07:04.276876+00	2026-12-23 08:07:04.276876+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T004
ba5c6fda-eb23-4140-8af7-18ad0633b8d0	\N	BL261223-0013	t	2026-12-23 09:05:54.702745+00	440.0000	0.0000	22.0000	462.0000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T09:05:54.1123735+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":440.0,"discountTotal":0,"taxableValueTotal":440.0,"cgstTotal":11.00,"sgstTotal":11.00,"igstTotal":0,"cessTotal":0,"taxTotal":22.00,"grandTotal":462.00,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"dc6030ef-e181-4b01-aa3a-40f7f505de55","productId":"6041ed43-f9af-4890-8b3a-4d443a036547","productName":"dupudu pothu pulav full","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":420.0,"grossAmount":420.0,"discountShare":0,"taxableValue":420.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":10.50,"sgstAmount":10.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":21.00,"lineTotal":441.00},{"lineId":"bafc352e-9c23-4ba3-b865-99c44431c84c","productId":"8728295b-7cb3-47b5-98ba-5dc163b999b8","productName":"Water Bottle 1 Ltr","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":20.0,"grossAmount":20.0,"discountShare":0,"taxableValue":20.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":0.50,"sgstAmount":0.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":1.00,"lineTotal":21.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 09:05:55.055932+00	2026-12-23 09:05:55.055932+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T013
55bc9c02-420d-492c-9fd9-e45a7fe4490e	\N	BL261223-0016	t	2026-12-23 09:08:19.651831+00	340.0000	0.0000	17.0000	357.0000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T09:08:19.1315354+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":340.0,"discountTotal":0,"taxableValueTotal":340.0,"cgstTotal":8.50,"sgstTotal":8.50,"igstTotal":0,"cessTotal":0,"taxTotal":17.00,"grandTotal":357.00,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"a345e5a5-b3b9-4ced-a8fe-daaa08369e70","productId":"6f240d85-0805-4ed9-a02a-6d6b6ecdaba5","productName":"chicken dum biryani full","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":340.0,"grossAmount":340.0,"discountShare":0,"taxableValue":340.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":8.50,"sgstAmount":8.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":17.00,"lineTotal":357.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 09:08:19.910649+00	2026-12-23 09:08:19.910649+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T016
4d456804-ede9-444c-ac07-7ddf0737a119	\N	BL261223-0018	t	2026-12-23 09:10:15.686786+00	170.0000	0.0000	8.5000	178.5000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T09:10:15.1658269+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":170.0,"discountTotal":0,"taxableValueTotal":170.0,"cgstTotal":4.25,"sgstTotal":4.25,"igstTotal":0,"cessTotal":0,"taxTotal":8.50,"grandTotal":178.50,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"9e55574d-87fd-4cf6-8383-0799ff0588ee","productId":"011f0167-3803-4f22-b383-89130aa24a9d","productName":"Chicken Fry Pulav Mini","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":170.0,"grossAmount":170.0,"discountShare":0,"taxableValue":170.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":4.25,"sgstAmount":4.25,"igstAmount":0,"cessAmount":0,"lineTaxTotal":8.50,"lineTotal":178.50}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 09:10:15.946298+00	2026-12-23 09:10:15.946298+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T018
4b274e3f-01c5-4c94-b421-84ca36b06d40	\N	BL261223-0019	t	2026-12-23 09:15:30.195001+00	335.0000	0.0000	16.7600	351.7600	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T09:15:29.6391588+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":335.0,"discountTotal":0,"taxableValueTotal":335.0,"cgstTotal":8.38,"sgstTotal":8.38,"igstTotal":0,"cessTotal":0,"taxTotal":16.76,"grandTotal":351.76,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"7f2485aa-2ec4-492e-9dd1-55640b731403","productId":"ba0c6a3a-e5d5-4910-a3ad-9d34976f8dff","productName":"chittimutyala pulav full","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":300.0,"grossAmount":300.0,"discountShare":0,"taxableValue":300.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":7.50,"sgstAmount":7.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":15.00,"lineTotal":315.00},{"lineId":"5348a6b1-1235-4ea4-8e1b-f2cd846c6f6f","productId":"a0f6ff97-6c5d-41d6-a07b-cb82a2cdfa02","productName":"Thumps Up 300 ml","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":25.0,"grossAmount":25.0,"discountShare":0,"taxableValue":25.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":0.63,"sgstAmount":0.63,"igstAmount":0,"cessAmount":0,"lineTaxTotal":1.26,"lineTotal":26.26},{"lineId":"7da38535-b46a-49f7-861e-51b8cf55b93f","productId":"b733579e-5324-4882-8176-142917ac54fb","productName":"Water Bottle Half Ltr","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":10.0,"grossAmount":10.0,"discountShare":0,"taxableValue":10.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":0.25,"sgstAmount":0.25,"igstAmount":0,"cessAmount":0,"lineTaxTotal":0.50,"lineTotal":10.50}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 09:15:30.455776+00	2026-12-23 09:15:30.455776+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T019
0f279196-8d83-449c-a9cc-fd358dbf1c1d	\N	BL261223-0020	t	2026-12-23 09:18:45.902084+00	290.0000	0.0000	14.5000	304.5000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T09:18:45.311537+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":290.0,"discountTotal":0,"taxableValueTotal":290.0,"cgstTotal":7.25,"sgstTotal":7.25,"igstTotal":0,"cessTotal":0,"taxTotal":14.50,"grandTotal":304.50,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"72e8302a-cf08-4cb6-8c4f-8fa143e17789","productId":"81ff6084-c1c6-4eb3-849b-b7a78d9ecb6b","productName":"Chicken Fry Pulav Large","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":270.0,"grossAmount":270.0,"discountShare":0,"taxableValue":270.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":6.75,"sgstAmount":6.75,"igstAmount":0,"cessAmount":0,"lineTaxTotal":13.50,"lineTotal":283.50},{"lineId":"e6dcc45f-da8b-4b2b-ae5c-c15881350a0b","productId":"8728295b-7cb3-47b5-98ba-5dc163b999b8","productName":"Water Bottle 1 Ltr","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":20.0,"grossAmount":20.0,"discountShare":0,"taxableValue":20.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":0.50,"sgstAmount":0.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":1.00,"lineTotal":21.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 09:18:46.183887+00	2026-12-23 09:18:46.183887+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T020
d94c219b-3e12-4c12-a347-87dc67312767	\N	BL261223-0023	t	2026-12-23 09:20:04.131961+00	345.0000	0.0000	17.2600	362.2600	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T09:20:03.6078903+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":345.0,"discountTotal":0,"taxableValueTotal":345.0,"cgstTotal":8.63,"sgstTotal":8.63,"igstTotal":0,"cessTotal":0,"taxTotal":17.26,"grandTotal":362.26,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"fbf854d4-06f6-4904-8b1a-97fe91e88eb9","productId":"ba0c6a3a-e5d5-4910-a3ad-9d34976f8dff","productName":"chittimutyala pulav full","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":320.0,"grossAmount":320.0,"discountShare":0,"taxableValue":320.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":8.00,"sgstAmount":8.00,"igstAmount":0,"cessAmount":0,"lineTaxTotal":16.00,"lineTotal":336.00},{"lineId":"742c75b8-ea35-493b-8128-b5bb7094ce62","productId":"a0f6ff97-6c5d-41d6-a07b-cb82a2cdfa02","productName":"Thumps Up 300 ml","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":25.0,"grossAmount":25.0,"discountShare":0,"taxableValue":25.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":0.63,"sgstAmount":0.63,"igstAmount":0,"cessAmount":0,"lineTaxTotal":1.26,"lineTotal":26.26}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 09:20:04.393978+00	2026-12-23 09:20:04.393978+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T023
1ed2c944-1f7a-4bdd-96e5-dbdeb5428ffe	\N	BL261223-0026	t	2026-12-23 09:20:24.788527+00	465.0000	0.0000	23.2600	488.2600	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T09:20:24.2715766+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":465.0,"discountTotal":0,"taxableValueTotal":465.0,"cgstTotal":11.63,"sgstTotal":11.63,"igstTotal":0,"cessTotal":0,"taxTotal":23.26,"grandTotal":488.26,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"bc1a8b18-5092-4c11-b3e3-31365fb29389","productId":"6041ed43-f9af-4890-8b3a-4d443a036547","productName":"dupudu pothu pulav full","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":440.0,"grossAmount":440.0,"discountShare":0,"taxableValue":440.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":11.00,"sgstAmount":11.00,"igstAmount":0,"cessAmount":0,"lineTaxTotal":22.00,"lineTotal":462.00},{"lineId":"bf2f89f6-6d35-4fe6-aded-7ea018e65897","productId":"a0f6ff97-6c5d-41d6-a07b-cb82a2cdfa02","productName":"Thumps Up 300 ml","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":25.0,"grossAmount":25.0,"discountShare":0,"taxableValue":25.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":0.63,"sgstAmount":0.63,"igstAmount":0,"cessAmount":0,"lineTaxTotal":1.26,"lineTotal":26.26}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 09:20:25.046864+00	2026-12-23 09:20:25.046864+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T026
4c219d35-698b-4963-8826-1f2716edb312	\N	BL261223-0032	t	2026-12-23 09:41:12.827302+00	200.0000	0.0000	10.0000	210.0000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T09:41:12.2333954+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":200.0,"discountTotal":0,"taxableValueTotal":200.0,"cgstTotal":5.00,"sgstTotal":5.00,"igstTotal":0,"cessTotal":0,"taxTotal":10.00,"grandTotal":210.00,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"a1612b12-0d4d-4255-860c-379f61348338","productId":"011f0167-3803-4f22-b383-89130aa24a9d","productName":"Chicken Fry Pulav Mini","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":180.0,"grossAmount":180.0,"discountShare":0,"taxableValue":180.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":4.50,"sgstAmount":4.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":9.00,"lineTotal":189.00},{"lineId":"9cb49d8e-c2b4-48ea-85bc-8b0c1fb0b127","productId":"8728295b-7cb3-47b5-98ba-5dc163b999b8","productName":"Water Bottle 1 Ltr","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":20.0,"grossAmount":20.0,"discountShare":0,"taxableValue":20.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":0.50,"sgstAmount":0.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":1.00,"lineTotal":21.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 09:41:13.185149+00	2026-12-23 09:41:13.185149+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T032
034322f4-7617-45af-9ff8-4278f4feab65	\N	BL261223-0036	t	2026-12-23 09:42:01.282519+00	180.0000	0.0000	9.0000	189.0000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T09:42:00.7635122+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":180.0,"discountTotal":0,"taxableValueTotal":180.0,"cgstTotal":4.50,"sgstTotal":4.50,"igstTotal":0,"cessTotal":0,"taxTotal":9.00,"grandTotal":189.00,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"59cbd298-6e24-4dcf-a103-c77e4b4044db","productId":"011f0167-3803-4f22-b383-89130aa24a9d","productName":"Chicken Fry Pulav Mini","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":180.0,"grossAmount":180.0,"discountShare":0,"taxableValue":180.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":4.50,"sgstAmount":4.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":9.00,"lineTotal":189.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 09:42:01.541202+00	2026-12-23 09:42:01.541202+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T036
fd46288d-00ac-48f7-beb3-b1cbb8dd5a7c	\N	BL261223-0039	t	2026-12-23 09:42:37.576725+00	580.0000	0.0000	29.0000	609.0000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-23T09:42:37.0522306+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":580.0,"discountTotal":0,"taxableValueTotal":580.0,"cgstTotal":14.50,"sgstTotal":14.50,"igstTotal":0,"cessTotal":0,"taxTotal":29.00,"grandTotal":609.00,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"b29bd187-e6e1-4086-8580-110706f43bc5","productId":"c22f9ad7-6a8f-4888-a949-a247589d35fe","productName":"chicken dum biryani half","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":240.0,"grossAmount":240.0,"discountShare":0,"taxableValue":240.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":6.00,"sgstAmount":6.00,"igstAmount":0,"cessAmount":0,"lineTaxTotal":12.00,"lineTotal":252.00},{"lineId":"07a440a2-0dfa-4988-a6bd-d916e23cb6ed","productId":"ba0c6a3a-e5d5-4910-a3ad-9d34976f8dff","productName":"chittimutyala pulav full","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":320.0,"grossAmount":320.0,"discountShare":0,"taxableValue":320.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":8.00,"sgstAmount":8.00,"igstAmount":0,"cessAmount":0,"lineTaxTotal":16.00,"lineTotal":336.00},{"lineId":"ccdf35b0-3ae6-4e48-b0b3-9f52fa38ce0b","productId":"8728295b-7cb3-47b5-98ba-5dc163b999b8","productName":"Water Bottle 1 Ltr","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":20.0,"grossAmount":20.0,"discountShare":0,"taxableValue":20.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":0.50,"sgstAmount":0.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":1.00,"lineTotal":21.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-23 09:42:37.838609+00	2026-12-23 09:42:37.838609+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T039
9526626b-725f-46d2-b73d-360854ccb370	\N	BL261224-0053	t	2026-12-24 08:46:02.152812+00	20.0000	0.0000	1.0000	21.0000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-24T08:46:01.4882912+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":20.0,"discountTotal":0,"taxableValueTotal":20.0,"cgstTotal":0.50,"sgstTotal":0.50,"igstTotal":0,"cessTotal":0,"taxTotal":1.00,"grandTotal":21.00,"roundOffAmount":0,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"c08e7d55-6806-4a9f-9925-0db9d74736e8","productId":"aac1454e-211a-4b7e-8d80-907d43223e82","productName":"Pepsi","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":20.0,"grossAmount":20.0,"discountShare":0,"taxableValue":20.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":0.50,"sgstAmount":0.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":1.00,"lineTotal":21.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-24 08:46:02.49276+00	2026-12-24 08:46:02.49276+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T053
3ef80afa-6919-41e1-8410-a4e81b1f669b	\N	BL261224-0003	t	2026-12-24 12:29:56.599422+00	270.0000	0.0000	13.5000	283.5000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-24T12:29:55.9900196+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":270.0,"discountTotal":0,"taxableValueTotal":270.0,"cgstTotal":6.75,"sgstTotal":6.75,"igstTotal":0,"cessTotal":0,"taxTotal":13.50,"grandTotal":283.50,"roundOffAmount":0,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"d54a79aa-7d02-45b6-a3a1-33120d20401e","productId":"81ff6084-c1c6-4eb3-849b-b7a78d9ecb6b","productName":"Chicken Fry Pulav Large","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":270.0,"grossAmount":270.0,"discountShare":0,"taxableValue":270.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":6.75,"sgstAmount":6.75,"igstAmount":0,"cessAmount":0,"lineTaxTotal":13.50,"lineTotal":283.50}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-24 12:29:56.960959+00	2026-12-24 12:29:56.960959+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T003
85f80d39-b2ba-4ed2-b2e8-9d71f6da964d	\N	BL261224-0007	t	2026-12-24 12:53:41.273516+00	540.0000	0.0000	27.0000	567.0000	{"schemaVersion":1,"calculatedAtUtc":"2026-12-24T12:53:40.7597727+00:00","documentType":0,"jurisdictionMode":0,"gstin":"27AAAAA0000A1Z5","branchStateCode":"27","placeOfSupplyStateCode":"27","subtotalBeforeDiscount":540.0,"discountTotal":0,"taxableValueTotal":540.0,"cgstTotal":13.50,"sgstTotal":13.50,"igstTotal":0,"cessTotal":0,"taxTotal":27.00,"grandTotal":567.00,"roundOffAmount":0,"discountAllocatedBeforeTax":true,"lines":[{"lineId":"ceb79605-bfbd-4eb9-a9b9-1e10e294376c","productId":"6f240d85-0805-4ed9-a02a-6d6b6ecdaba5","productName":"chicken dum biryani full","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":320.0,"grossAmount":320.0,"discountShare":0,"taxableValue":320.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":8.00,"sgstAmount":8.00,"igstAmount":0,"cessAmount":0,"lineTaxTotal":16.00,"lineTotal":336.00},{"lineId":"e26015ba-2f89-4e5c-9824-891917c3adfc","productId":"c22f9ad7-6a8f-4888-a949-a247589d35fe","productName":"chicken dum biryani half","hsnSac":"996331","classificationCode":"GST5","supplyCategory":0,"quantity":1,"unitPrice":220.0,"grossAmount":220.0,"discountShare":0,"taxableValue":220.0,"isInclusive":false,"cgstRate":2.5,"sgstRate":2.5,"igstRate":5,"cessRate":0,"cgstAmount":5.50,"sgstAmount":5.50,"igstAmount":0,"cessAmount":0,"lineTaxTotal":11.00,"lineTotal":231.00}]}	01a28892-ec2f-7865-9516-d1e2a4f6b97e	2026-12-24 12:53:41.531408+00	2026-12-24 12:53:41.531408+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	33333333-3333-3333-3333-333333333301	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	1	0.0000	1	T007
\.


--
-- Data for Name: BranchGstSettings; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."BranchGstSettings" ("Id", "RegistrationStatus", "Gstin", "TaxRegime", "BranchStateCode", "DiscountAllocatesBeforeTax", "DefaultDocumentType", "LegalBusinessName", "TradeName", "RegisteredAddress", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
01a28892-ec1a-79ad-9689-cc6d1ed732c8	2	27AAAAA0000A1Z5	0	27	t	0	Demo Restaurant Pvt Ltd	Demo Diner	Mumbai, Maharashtra	2026-12-18 09:54:19.866736+00	2026-12-18 09:54:19.866736+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201
\.


--
-- Data for Name: BranchReportingSettings; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."BranchReportingSettings" ("Id", "TimeZoneId", "WeekStartsOn", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
01a28892-ebca-74d1-9717-7adaf36a6cc3	Asia/Kolkata	1	2026-12-18 09:54:19.866736+00	2026-12-18 09:54:19.866736+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201
\.


--
-- Data for Name: Branches; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Branches" ("Id", "Name", "Code", "AddressLine1", "City", "State", "PostalCode", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId") FROM stdin;
22222222-2222-2222-2222-222222222201	Main Counter	MAIN	\N	Samarlakota	\N	\N	t	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0	11111111-1111-1111-1111-111111111101
\.


--
-- Data for Name: Categories; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Categories" ("Id", "Name", "SortOrder", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId", "KitchenStationId", "PrinterId") FROM stdin;
a13f4d53-b95e-417b-96ab-cc9c687e0b0f	PULAV'S	0	t	2026-12-18 10:04:02.674113+00	2026-12-18 10:04:02.674113+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
01a26f41-89c6-743f-b212-6815d2c70c5a	Combos	0	f	2026-12-18 15:45:10.752346+00	2026-12-18 15:48:28.989768+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
01a26f41-8695-712d-9070-a348928a9170	Drinks	0	f	2026-12-18 15:45:11.348285+00	2026-12-18 15:48:31.969077+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
a1000001-0001-0001-0001-000000000001	Mains	0	f	2026-12-18 15:45:11.918042+00	2026-12-18 15:48:33.203691+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
a1000001-0001-0001-0001-000000000003	Sweets	0	f	2026-12-18 15:45:12.491129+00	2026-12-18 15:48:36.787301+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
3a4c1bc3-bca8-4900-969c-cbc93db93eda	STATER'S	0	t	2026-12-23 08:03:42.128773+00	2026-12-23 08:03:42.128773+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
d0ac3e5e-f6ba-478d-9298-166bda9cce03	VEG STATER'S	0	t	2026-12-23 09:02:18.623012+00	2026-12-23 09:02:18.623012+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
35291212-406e-4ce5-873f-e6daa1bccece	NON VEG -FRIDE RICE	0	t	2026-12-23 09:02:19.150455+00	2026-12-23 09:02:19.150455+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
18cc5c42-b1c8-451c-b19e-c913999dea7a	VEG - FRIDE RICE	0	t	2026-12-23 09:02:19.660831+00	2026-12-23 09:02:19.660831+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
a7e9ea8d-a12e-4cfe-b3cc-92046acf7ced	CURRIES	0	t	2026-12-23 09:02:20.161674+00	2026-12-23 09:02:20.161674+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
4d77c051-80fa-454f-8558-dccc19d9d3e2	BEVERAGE'S	0	t	2026-12-23 09:02:20.738013+00	2026-12-23 09:02:20.738013+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N
\.


--
-- Data for Name: Devices; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Devices" ("Id", "Name", "DeviceKey", "Platform", "IsRegistered", "RegisteredAtUtc", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: DiningTables; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."DiningTables" ("Id", "Name", "Capacity", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: Expenses; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Expenses" ("Id", "Category", "Description", "Amount", "ExpenseDateUtc", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: InvoiceTemplateAssignments; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."InvoiceTemplateAssignments" ("Id", "InvoiceTemplateId", "OrderType", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: InvoiceTemplates; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."InvoiceTemplates" ("Id", "Name", "TemplateVersion", "PaperWidthMm", "TemplateJson", "IsDefault", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
01a28892-ec2f-7865-9516-d1e2a4f6b97e	Thermal 80mm	1	80	{\r\n  "schemaVersion": 1,\r\n  "name": "Thermal 80mm",\r\n  "templateVersion": 1,\r\n  "layoutKind": 80,\r\n  "paperWidthMm": 80,\r\n  "margins": {\r\n    "leftMm": 4,\r\n    "rightMm": 4,\r\n    "topMm": 6,\r\n    "bottomMm": 6\r\n  },\r\n  "restaurant": {\r\n    "legalName": "Demo Restaurant Pvt Ltd",\r\n    "tradeName": null,\r\n    "address": null,\r\n    "phone": null,\r\n    "email": null,\r\n    "gstin": "27AAAAA0000A1Z5",\r\n    "logoBase64": null\r\n  },\r\n  "title": {\r\n    "text": "Tax Invoice",\r\n    "alignment": 1,\r\n    "fontSizePt": 12\r\n  },\r\n  "labels": {\r\n    "billNumber": "Invoice No",\r\n    "tokenNumber": "Token",\r\n    "gstin": "GSTIN",\r\n    "hsnSac": "HSN/SAC",\r\n    "cgst": "CGST",\r\n    "sgst": "SGST",\r\n    "igst": "IGST",\r\n    "cess": "Cess",\r\n    "subtotal": "Subtotal",\r\n    "discount": "Discount",\r\n    "grandTotal": "Grand Total"\r\n  },\r\n  "fields": {\r\n    "showLogo": true,\r\n    "showGstin": true,\r\n    "showCustomer": true,\r\n    "showHsnSac": true,\r\n    "showTaxBreakup": true,\r\n    "showCgst": true,\r\n    "showSgst": true,\r\n    "showIgst": true,\r\n    "showCess": true,\r\n    "showQrCode": true,\r\n    "forceBillOfSupplyTitle": false\r\n  },\r\n  "typography": {\r\n    "bodyFontSizePt": 9,\r\n    "titleFontSizePt": 12\r\n  },\r\n  "header": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "footer": {\r\n    "customText": null,\r\n    "alignment": 1\r\n  },\r\n  "qr": {\r\n    "enabled": true,\r\n    "payloadTemplate": "{Gstin}|{BillNumber}|{GrandTotal}|{Date}"\r\n  }\r\n}	t	2026-12-18 09:54:19.866736+00	2026-12-18 09:54:19.866736+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201
\.


--
-- Data for Name: KitchenStations; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."KitchenStations" ("Id", "Name", "Code", "DefaultPrinterId", "IsActive", "DefaultPrinterId1", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
01a28892-ec46-73d8-9118-8426dba1c6b2	Bar	BAR	438fa5c7-3104-4f16-b520-0f0c34246d41	t	\N	2026-12-18 09:54:19.866736+00	2026-12-18 09:54:19.866736+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201
5d16a31c-b41d-4dc4-841c-90624032108a	Main Kitchen	MAIN	438fa5c7-3104-4f16-b520-0f0c34246d41	t	\N	2026-12-18 09:54:19.866736+00	2026-12-18 09:54:19.866736+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201
\.


--
-- Data for Name: KotTicketItems; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."KotTicketItems" ("Id", "KotTicketId", "OrderItemId", "ItemName", "Quantity", "Notes", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId", "CategoryId", "IsCancelled", "IsIncremental", "ProductId") FROM stdin;
\.


--
-- Data for Name: KotTickets; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."KotTickets" ("Id", "OrderId", "TicketNumber", "IsPrinted", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId", "IdempotencyKey", "IsIncremental", "KitchenStationId", "PrintedAtUtc", "PrinterId", "Status") FROM stdin;
\.


--
-- Data for Name: OrderItems; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."OrderItems" ("Id", "OrderId", "ProductId", "ProductVariantId", "ProductName", "Quantity", "UnitPrice", "LineTotal", "Notes", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: Orders; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Orders" ("Id", "OrderNumber", "OrderType", "Status", "DiningTableId", "TerminalId", "TokenNumber", "UserId", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: Organizations; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Organizations" ("Id", "Name", "Code", "Gstin", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus") FROM stdin;
11111111-1111-1111-1111-111111111101	Chittibabu	CHITTI	37MNPK0223JIZI	t	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
\.


--
-- Data for Name: Payments; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Payments" ("Id", "BillId", "Method", "Amount", "Reference", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId", "EntryType", "RecordedAtUtc") FROM stdin;
609b9dc9-4aaf-4761-bc22-6703028977aa	e1fae0f4-46fe-42a1-ad06-ab5412319547	0	619.5000	\N	2026-12-18 11:08:02.492353+00	2026-12-18 11:08:02.492353+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-18 11:08:02.4786+00
7c4eacbe-128f-40a5-9b8c-a8a895ac8817	4a636ad1-4caf-41a2-9093-734a4af12397	0	567.0000	\N	2026-12-18 15:47:12.926389+00	2026-12-18 15:47:12.926389+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-18 15:47:12.906522+00
285cceec-6849-4f15-9b50-ca3e28a6723c	05f31a41-f481-4190-9fb1-9e2de4d269a3	0	735.0000	\N	2026-12-18 15:49:13.483773+00	2026-12-18 15:49:13.483773+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-18 15:49:13.483632+00
bd9408fb-cf34-4412-8494-d610f03b7956	b5a988b6-9d20-4895-a36f-ed7cb4902892	0	619.5000	\N	2026-12-21 13:09:59.966183+00	2026-12-21 13:09:59.966183+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-21 13:09:59.941433+00
2a0ac32a-75a6-4f3d-b5f2-8a04000cf39a	d9121363-2562-44c8-9f5a-60fcf68bc257	0	661.5000	\N	2026-12-23 08:05:52.440166+00	2026-12-23 08:05:52.440166+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 08:05:52.417219+00
5e5f3f10-bad5-40ba-96c9-aea3cfbd2792	317a9ded-be76-446f-9846-6895b69831c4	0	766.5000	\N	2026-12-23 08:07:04.276876+00	2026-12-23 08:07:04.276876+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 08:07:04.276748+00
d82c09ba-c64b-4366-bda8-0ac122a1921f	ba5c6fda-eb23-4140-8af7-18ad0633b8d0	0	462.0000	\N	2026-12-23 09:05:55.055932+00	2026-12-23 09:05:55.055932+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 09:05:55.036525+00
d00c8330-61df-43f5-ab6d-faf542e6da71	55bc9c02-420d-492c-9fd9-e45a7fe4490e	0	357.0000	\N	2026-12-23 09:08:19.910649+00	2026-12-23 09:08:19.910649+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 09:08:19.910491+00
7e0f3860-66c7-4693-a9f9-728777d80eaa	4d456804-ede9-444c-ac07-7ddf0737a119	0	178.5000	\N	2026-12-23 09:10:15.946298+00	2026-12-23 09:10:15.946298+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 09:10:15.946153+00
22f8e0d8-dc38-4691-866f-152a28cdaf34	4b274e3f-01c5-4c94-b421-84ca36b06d40	0	351.7600	\N	2026-12-23 09:15:30.455776+00	2026-12-23 09:15:30.455776+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 09:15:30.455642+00
2d93d65c-78b1-4c56-ae16-acccfe3fa9a9	0f279196-8d83-449c-a9cc-fd358dbf1c1d	0	304.5000	\N	2026-12-23 09:18:46.183887+00	2026-12-23 09:18:46.183887+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 09:18:46.183741+00
aba27629-554f-41e1-a446-d572d6cb4ec0	d94c219b-3e12-4c12-a347-87dc67312767	0	362.2600	\N	2026-12-23 09:20:04.393978+00	2026-12-23 09:20:04.393978+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 09:20:04.393812+00
a166183b-b982-4dac-aa51-ed1d87a1c4c0	1ed2c944-1f7a-4bdd-96e5-dbdeb5428ffe	0	488.2600	\N	2026-12-23 09:20:25.046864+00	2026-12-23 09:20:25.046864+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 09:20:25.046734+00
f8944925-b16e-4f7a-a889-98e26e333b30	4c219d35-698b-4963-8826-1f2716edb312	0	210.0000	\N	2026-12-23 09:41:13.185149+00	2026-12-23 09:41:13.185149+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 09:41:13.165507+00
9373d539-6dc3-4811-babd-e603ec48fa63	034322f4-7617-45af-9ff8-4278f4feab65	0	189.0000	\N	2026-12-23 09:42:01.541202+00	2026-12-23 09:42:01.541202+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 09:42:01.541064+00
dc5b6c46-8659-403d-a873-38336f1fd73a	fd46288d-00ac-48f7-beb3-b1cbb8dd5a7c	0	609.0000	\N	2026-12-23 09:42:37.838609+00	2026-12-23 09:42:37.838609+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-23 09:42:37.838467+00
05f119f9-5630-4fed-81fd-5cb84965805a	9526626b-725f-46d2-b73d-360854ccb370	2	21.0000	\N	2026-12-24 08:46:02.49276+00	2026-12-24 08:46:02.49276+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-24 08:46:02.479221+00
7c06e0dc-c54c-446c-bcac-3c20faa7a85f	3ef80afa-6919-41e1-8410-a4e81b1f669b	2	283.5000	\N	2026-12-24 12:29:56.960959+00	2026-12-24 12:29:56.960959+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-24 12:29:56.938821+00
ceaef2a3-577a-4708-ac0d-06f71453ee4f	85f80d39-b2ba-4ed2-b2e8-9d71f6da964d	0	567.0000	\N	2026-12-24 12:53:41.531408+00	2026-12-24 12:53:41.531408+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	0	2026-12-24 12:53:41.531183+00
\.


--
-- Data for Name: Permissions; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Permissions" ("Id", "Code", "Name", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus") FROM stdin;
17f0f1bf-9a18-4c82-a453-8cfb14df6fe4	users.read	users read	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
1d5533f3-a9fb-4ad5-9a72-981c77362c4f	orders.write	orders write	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
267d7713-ad11-4c95-91d2-78da96a599a8	devices.register	devices register	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
3b38f698-a073-41b6-b25e-b5bfa33567e6	bills.write	bills write	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
6842e727-e0d3-42e6-aadf-a6055be44aa1	organizations.write	organizations write	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
6c804db3-d8ec-4769-9f23-69f5ad8c4b20	reports.read	reports read	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
78ac631f-b907-414b-88db-37ca2219806e	organizations.read	organizations read	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
7d6d05f7-c997-41f0-8f16-3fc1b7b0e7fa	catalog.write	catalog write	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
9436d6d1-15bf-4fb3-bd7c-33c43abead6a	printers.write	printers write	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
94bb2563-f0b6-46e2-bd98-0bed198c2d1c	branches.read	branches read	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
b6498785-b0f6-450f-adca-a415df714c5e	branches.write	branches write	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
c84a316b-0b63-4b4b-9e14-691036b50942	kitchen.read	kitchen read	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
cd955f8b-946f-4c66-aed0-c5483d820bec	users.write	users write	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0
\.


--
-- Data for Name: PrintJobs; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."PrintJobs" ("Id", "PrinterId", "JobType", "Status", "PayloadJson", "IdempotencyKey", "AttemptCount", "MaxAttempts", "LastError", "StartedAtUtc", "CompletedAtUtc", "KotTicketId", "BillId", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: Printers; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Printers" ("Id", "Name", "ConnectionType", "Address", "PaperWidthMm", "IsBillingPrinter", "IsKitchenPrinter", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId", "KitchenStationId", "LastStatus", "LastStatusAtUtc", "OpenCashDrawerOnReceipt", "SupportsCashDrawer") FROM stdin;
438fa5c7-3104-4f16-b520-0f0c34246d41	Kitchen TCP 80mm	2	127.0.0.1:9100	80	f	t	t	2026-12-18 09:54:19.866736+00	2026-12-18 09:54:19.866736+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	5d16a31c-b41d-4dc4-841c-90624032108a	\N	\N	f	f
d4367a65-d346-4a72-8e34-b0868c976b3e	Counter Receipt	0	Microsoft Print to PDF	80	t	f	t	2026-12-18 09:54:19.866736+00	2026-12-18 09:54:19.866736+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	\N	\N	\N	f	t
\.


--
-- Data for Name: ProductVariants; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."ProductVariants" ("Id", "ProductId", "Name", "PriceDelta", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: Products; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Products" ("Id", "CategoryId", "TaxClassificationId", "Name", "Sku", "HsnSac", "BasePrice", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId", "DineInBasePrice", "TakeawayBasePrice", "UnitCost") FROM stdin;
6f240d85-0805-4ed9-a02a-6d6b6ecdaba5	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	chicken dum biryani full	ITM-6F240D8508	\N	320.0000	t	2026-12-23 08:03:44.837884+00	2026-12-24 12:55:24.130111+00	4	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	340.0000	320.0000	0.0000
011f0167-3803-4f22-b383-89130aa24a9d	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	Chicken Fry Pulav Mini	ITM-011F016738	\N	170.0000	t	2026-12-18 10:04:04.077508+00	2026-12-18 10:28:11.041134+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	180.0000	170.0000	0.0000
00a33207-3584-4f81-b0b9-930b4f351e9a	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	Chicken Layer Kodi Pulav Full	ITM-00A3320735	\N	260.0000	t	2026-12-18 10:04:04.897765+00	2026-12-18 10:28:11.792547+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	250.0000	260.0000	0.0000
6bab5319-c136-461e-a0bd-ddb0d7eb4a67	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	Chicken Layer Kodi Pulav Half	ITM-6BAB5319C1	\N	160.0000	t	2026-12-18 10:04:05.720948+00	2026-12-18 10:28:12.499235+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	170.0000	160.0000	0.0000
c22f9ad7-6a8f-4888-a949-a247589d35fe	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	chicken dum biryani half	ITM-C22F9AD76A	\N	220.0000	t	2026-12-23 08:03:45.636985+00	2026-12-23 08:05:30.639389+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	240.0000	220.0000	0.0000
a0cbb89b-3bfe-40f3-af46-2a14649caa36	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	chicken joint pulav full	ITM-A0CBB89B3B	\N	350.0000	t	2026-12-23 08:03:46.420097+00	2026-12-23 08:05:31.44033+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	370.0000	350.0000	0.0000
e3218ed3-f3d6-42c1-aa40-f36decef329e	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	chicken joint pulav half	ITM-E3218ED3F3	\N	250.0000	t	2026-12-23 08:03:47.207177+00	2026-12-23 08:05:32.21132+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
2a3de613-7661-4a36-a19e-5d66b54af4cd	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	chittimutyala puiav half	ITM-2A3DE61376	\N	200.0000	t	2026-12-23 08:03:47.993173+00	2026-12-23 08:05:32.980107+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	220.0000	200.0000	0.0000
ba0c6a3a-e5d5-4910-a3ad-9d34976f8dff	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	chittimutyala pulav full	ITM-BA0C6A3AE5	\N	300.0000	t	2026-12-23 08:03:48.785525+00	2026-12-23 08:05:33.756767+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	320.0000	300.0000	0.0000
6041ed43-f9af-4890-8b3a-4d443a036547	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	dupudu pothu pulav full	ITM-6041ED43F9	\N	420.0000	t	2026-12-23 08:03:49.574556+00	2026-12-23 08:05:34.52595+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	440.0000	420.0000	0.0000
c0d451ee-f936-4423-98d6-f26e4b01a6d2	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	dupudu pothu pulav half	ITM-C0D451EEF9	\N	250.0000	t	2026-12-23 08:03:50.359875+00	2026-12-23 08:05:35.291306+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
422226c2-169e-42c4-9d19-9969855340d9	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	gongura joint pulav full	ITM-422226C216	\N	400.0000	t	2026-12-23 08:03:51.144996+00	2026-12-23 08:05:36.070676+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	420.0000	400.0000	0.0000
835bbd28-181c-45db-9de1-caa8e6d8f1b4	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	gongura joint pulav half	ITM-835BBD2818	\N	250.0000	t	2026-12-23 08:03:51.946155+00	2026-12-23 08:05:36.855277+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
aa8a1a7d-0785-49bf-b587-ec30f17b3b2c	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	mixed pulav	ITM-AA8A1A7D07	\N	350.0000	t	2026-12-23 08:03:52.730952+00	2026-12-23 08:05:37.655536+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	370.0000	350.0000	0.0000
da350060-9a7d-49e7-93ff-63fb8fb3c10e	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	mogali biryani	ITM-DA3500609A	\N	400.0000	t	2026-12-23 08:03:53.515996+00	2026-12-23 08:05:38.462259+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	420.0000	400.0000	0.0000
4fd47adb-9588-4ed3-9045-223c7b5a5b7c	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	mutton chittimutyala pulav full	ITM-4FD47ADB95	\N	400.0000	t	2026-12-23 08:03:54.3012+00	2026-12-23 08:05:39.25534+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	420.0000	400.0000	0.0000
6abe99f4-a65c-4a51-9799-2a3eae5d5292	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	mutton chittimutyala pulav half	ITM-6ABE99F4A6	\N	250.0000	t	2026-12-23 08:03:55.094002+00	2026-12-23 08:05:40.041402+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
81ff6084-c1c6-4eb3-849b-b7a78d9ecb6b	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	Chicken Fry Pulav Large	ITM-81FF6084C1	\N	270.0000	t	2026-12-23 07:59:30.391571+00	2026-12-23 07:59:45.52352+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	280.0000	270.0000	0.0000
aac1454e-211a-4b7e-8d80-907d43223e82	4d77c051-80fa-454f-8558-dccc19d9d3e2	\N	Pepsi	ITM-AAC1454E21	\N	20.0000	t	2026-12-23 09:02:21.314821+00	2026-12-23 09:04:50.853388+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	20.0000	20.0000	0.0000
4460a57f-483d-433a-a996-523d2b97953c	4d77c051-80fa-454f-8558-dccc19d9d3e2	\N	Thumps Up 1 Ltr	ITM-4460A57F48	\N	50.0000	t	2026-12-23 09:02:22.089199+00	2026-12-23 09:04:51.664216+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	50.0000	50.0000	0.0000
c53d57bb-4023-4d9d-a637-5982f4819d5d	4d77c051-80fa-454f-8558-dccc19d9d3e2	\N	Thumps Up 200 ml	ITM-C53D57BB40	\N	15.0000	t	2026-12-23 09:02:22.910605+00	2026-12-23 09:04:52.432391+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	15.0000	15.0000	0.0000
9ed387b9-738b-4f70-b15e-b97871409c86	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	mutton fry pulav full	ITM-9ED387B973	\N	350.0000	t	2026-12-23 08:03:55.669486+00	2026-12-23 08:05:40.82115+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	370.0000	350.0000	0.0000
7aff566f-4174-473e-bd55-fc3edc7ae8df	a7e9ea8d-a12e-4cfe-b3cc-92046acf7ced	\N	Chicken Curry	ITM-7AFF566F41	\N	150.0000	t	2026-12-23 09:02:25.968568+00	2026-12-23 09:04:55.52257+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	170.0000	150.0000	0.0000
a7cbf5e8-686a-4ca9-880e-c1b50405428d	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	prawns 65	ITM-A7CBF5E868	\N	300.0000	t	2026-12-23 08:04:23.217275+00	2026-12-23 08:06:10.294474+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	320.0000	300.0000	0.0000
4c01440e-2259-48af-9ae4-dfe56b5e44a4	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	sezwan chicken	ITM-4C01440E22	\N	280.0000	t	2026-12-23 08:04:24.582017+00	2026-12-23 08:06:11.84252+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	300.0000	280.0000	0.0000
7f54079f-19bd-4b96-b8f3-813db41f3485	18cc5c42-b1c8-451c-b19e-c913999dea7a	\N	Panner Fride Rice	ITM-7F54079F19	\N	250.0000	t	2026-12-23 09:03:08.198028+00	2026-12-23 09:05:35.50954+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
e5d7b7ee-ac2e-4b61-a791-0c9ad4a74a86	18cc5c42-b1c8-451c-b19e-c913999dea7a	\N	Sezwan Veg Fride Rice	ITM-E5D7B7EEAC	\N	200.0000	t	2026-12-23 09:03:08.961484+00	2026-12-23 09:05:36.273647+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	220.0000	200.0000	0.0000
3215c190-2e2e-436d-afd7-e8af567f6f86	18cc5c42-b1c8-451c-b19e-c913999dea7a	\N	Special Veg Fride Rice	ITM-3215C1902E	\N	280.0000	t	2026-12-23 09:03:09.745708+00	2026-12-23 09:05:37.045095+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	300.0000	280.0000	0.0000
7f145596-2326-4fde-b919-a68edb50c739	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	prawns chittimutyala puiav full	ITM-7F14559623	\N	400.0000	t	2026-12-23 08:03:56.992593+00	2026-12-23 08:05:42.376586+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	420.0000	400.0000	0.0000
94eac2af-ceb7-4931-903f-cd725d7336e5	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	prawns chittimutyala pulav half	ITM-94EAC2AFCE	\N	250.0000	t	2026-12-23 08:03:57.780055+00	2026-12-23 08:05:43.153629+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
c0b6364c-603c-419e-9d55-a61e2dacbd50	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	prawns fry pulav full	ITM-C0B6364C60	\N	350.0000	t	2026-12-23 08:03:58.328196+00	2026-12-23 08:05:43.928148+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	370.0000	350.0000	0.0000
27b7c9ca-3a56-4870-8628-df9792881b01	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	prawns fry pulav half	ITM-27B7C9CA3A	\N	220.0000	t	2026-12-23 08:03:59.134576+00	2026-12-23 08:05:44.701446+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	240.0000	220.0000	0.0000
c4ec274f-a0c1-44bb-b43f-1cbcec8b205c	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	555 chickwen	ITM-C4EC274FA0	\N	280.0000	t	2026-12-23 08:04:01.054741+00	2026-12-23 08:05:47.043525+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	300.0000	280.0000	0.0000
7482309c-8069-4c53-9c72-0dcb35fc7026	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	CHICKEN LIVER FRY HALF	ITM-7482309C80	\N	100.0000	t	2026-12-23 08:04:03.146389+00	2026-12-23 08:05:49.359459+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	120.0000	100.0000	0.0000
1e950f61-75a9-4eee-b195-643a127be0ef	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	CHILLI CHICKEN	ITM-1E950F6175	\N	260.0000	t	2026-12-23 08:04:05.059141+00	2026-12-23 08:05:51.678343+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	280.0000	260.0000	0.0000
c8e53dc8-233f-4c7f-96ed-102ba93a092e	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	Mutton Gee Roast	ITM-C8E53DC823	\N	320.0000	t	2026-12-23 08:04:07.182087+00	2026-12-23 08:05:54.031162+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	340.0000	320.0000	0.0000
9ba3278a-8761-44d6-8ced-30ece35a1b4e	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	chicken joint 1	ITM-9BA3278A87	\N	90.0000	t	2026-12-23 08:04:08.515928+00	2026-12-23 08:05:55.572735+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	110.0000	90.0000	0.0000
8db69db0-1b3d-4740-8e33-c5c7d7667b72	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	chicken manchuria	ITM-8DB69DB01B	\N	260.0000	t	2026-12-23 08:04:10.408076+00	2026-12-23 08:05:57.885018+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	280.0000	260.0000	0.0000
d5c1c33b-4855-4da7-8d0e-850e58242596	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	chilli fish	ITM-D5C1C33B48	\N	270.0000	t	2026-12-23 08:04:12.547504+00	2026-12-23 08:06:00.200561+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	290.0000	270.0000	0.0000
d0e6c631-0aae-439e-b26d-598e9a2a565c	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	dragon chicken	ITM-D0E6C6310A	\N	270.0000	t	2026-12-23 08:04:14.622953+00	2026-12-23 08:06:01.743293+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	290.0000	270.0000	0.0000
0029fb71-fc16-41ff-8e59-6c60d43cd38b	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	fish fry	ITM-0029FB71FC	\N	250.0000	t	2026-12-23 08:04:15.413792+00	2026-12-23 08:06:02.514098+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
30a3d510-ee7a-4828-9626-4d8e06d7ddcd	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	ginger chicken	ITM-30A3D510EE	\N	270.0000	t	2026-12-23 08:04:16.252412+00	2026-12-23 08:06:03.30481+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	290.0000	270.0000	0.0000
414cacee-f4ec-488c-b4fb-42e86d8e3300	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	kodi pakodi	ITM-414CACEEF4	\N	180.0000	t	2026-12-23 08:04:17.601368+00	2026-12-23 08:06:04.848713+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	200.0000	180.0000	0.0000
b3ec9981-b453-4ccb-960e-29e4c96f0a1b	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	lemon chicken	ITM-B3EC9981B4	\N	260.0000	t	2026-12-23 08:04:19.21035+00	2026-12-23 08:06:05.620874+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	280.0000	260.0000	0.0000
b886eb04-24a7-45a7-8d5c-9cdb33ad3be6	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	nettalu fry full	ITM-B886EB0424	\N	250.0000	t	2026-12-23 08:04:21.113644+00	2026-12-23 08:06:07.96644+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
8728295b-7cb3-47b5-98ba-5dc163b999b8	4d77c051-80fa-454f-8558-dccc19d9d3e2	\N	Water Bottle 1 Ltr	ITM-8728295B7C	\N	20.0000	t	2026-12-23 09:02:24.435052+00	2026-12-23 09:04:53.996019+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	20.0000	20.0000	0.0000
b733579e-5324-4882-8176-142917ac54fb	4d77c051-80fa-454f-8558-dccc19d9d3e2	\N	Water Bottle Half Ltr	ITM-B733579E53	\N	10.0000	t	2026-12-23 09:02:25.197701+00	2026-12-23 09:04:54.758076+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	10.0000	10.0000	0.0000
a29308d0-a0f7-4b82-92ff-82cabcee7fca	a7e9ea8d-a12e-4cfe-b3cc-92046acf7ced	\N	Fish Pulusu	ITM-A29308D0A0	\N	120.0000	t	2026-12-23 09:02:26.731111+00	2026-12-23 09:04:56.287979+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	140.0000	120.0000	0.0000
dd75f1d0-a569-4900-b5eb-afc182fb07b6	35291212-406e-4ce5-873f-e6daa1bccece	\N	Chicken Fride Rice Full	ITM-DD75F1D0A5	\N	160.0000	t	2026-12-23 09:02:27.491764+00	2026-12-23 09:04:57.056549+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	180.0000	160.0000	0.0000
001042ca-ece0-4779-aa86-6c398f661618	35291212-406e-4ce5-873f-e6daa1bccece	\N	Chicken Fride Rice Half	ITM-001042CAEC	\N	250.0000	t	2026-12-23 09:02:28.267503+00	2026-12-23 09:04:57.831942+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
ce1c9727-f338-42f4-9a95-4e8649d4c72c	35291212-406e-4ce5-873f-e6daa1bccece	\N	Chicken Fry Piece Fride Rice	ITM-CE1C9727F3	\N	270.0000	t	2026-12-23 09:02:29.029638+00	2026-12-23 09:04:58.591507+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	290.0000	270.0000	0.0000
f2a43c7d-0625-4871-bf59-add16888329e	35291212-406e-4ce5-873f-e6daa1bccece	\N	Egg Fride Rice Full	ITM-F2A43C7D06	\N	180.0000	t	2026-12-23 09:02:29.790715+00	2026-12-23 09:04:59.354222+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	200.0000	180.0000	0.0000
ec7a9277-07e5-4de2-87a4-ebb476795aa8	35291212-406e-4ce5-873f-e6daa1bccece	\N	Egg Fride Rice Half	ITM-EC7A927707	\N	130.0000	t	2026-12-23 09:02:30.553624+00	2026-12-23 09:05:00.118693+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	150.0000	130.0000	0.0000
79fc75bc-56bf-48ec-aab9-ae817e02936d	18cc5c42-b1c8-451c-b19e-c913999dea7a	\N	Curd Rice	ITM-79FC75BC56	\N	120.0000	t	2026-12-23 09:03:06.653949+00	2026-12-23 09:05:33.722665+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	140.0000	120.0000	0.0000
8eac6681-cb99-4397-8119-600f0e0cf3d3	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	semi gravy joint pulav full	ITM-8EAC6681CB	\N	400.0000	t	2026-12-23 08:03:59.688115+00	2026-12-23 08:05:45.489999+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	420.0000	400.0000	0.0000
59685200-9079-44b6-ba47-3fbd51ec88f2	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	CHICKEN FRY	ITM-5968520090	\N	200.0000	t	2026-12-23 08:04:01.816221+00	2026-12-23 08:05:47.819815+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	220.0000	200.0000	0.0000
0bfbd70b-d0fd-49b3-9f59-8e12b268df2e	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	CHICKEN LOLLIPOPS DRY	ITM-0BFBD70BD0	\N	200.0000	t	2026-12-23 08:04:03.723652+00	2026-12-23 08:05:50.130224+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	220.0000	200.0000	0.0000
8b1e56d2-a405-4350-a0af-3cfe09320875	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	Chicken rayalaseema	ITM-8B1E56D2A4	\N	280.0000	t	2026-12-23 08:04:06.395522+00	2026-12-23 08:05:53.25644+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	300.0000	280.0000	0.0000
06fbf526-4624-46ac-94c3-ffdf979a45f6	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	chicken majestics	ITM-06FBF52646	\N	300.0000	t	2026-12-23 08:04:09.852373+00	2026-12-23 08:05:57.114422+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	320.0000	300.0000	0.0000
9891929f-35fd-453b-ae59-437ddc48f4a2	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	chicken wings wet	ITM-9891929F35	\N	200.0000	t	2026-12-23 08:04:11.757463+00	2026-12-23 08:05:59.429193+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	220.0000	200.0000	0.0000
36cccbb3-4885-41f1-9e16-8808b95d44b5	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	chilli prawns	ITM-36CCCBB348	\N	290.0000	t	2026-12-23 08:04:13.128261+00	2026-12-23 08:06:00.971097+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	310.0000	290.0000	0.0000
58ac02e7-add8-4460-9edc-92daa779ef98	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	gongura chicken joint	ITM-58AC02E7AD	\N	120.0000	t	2026-12-23 08:04:16.810436+00	2026-12-23 08:06:04.07496+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	140.0000	120.0000	0.0000
7ab48b37-d794-478d-94d6-3b51382d64f7	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	papper prawns	ITM-7AB48B37D7	\N	300.0000	t	2026-12-23 08:04:22.43686+00	2026-12-23 08:06:09.507972+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	320.0000	300.0000	0.0000
49042b58-0427-46ea-adf0-63c17abb5d5c	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	semi gravy chicken joint	ITM-49042B5804	\N	120.0000	t	2026-12-23 08:04:23.77746+00	2026-12-23 08:06:11.062557+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	140.0000	120.0000	0.0000
818d3b33-46b7-4349-a043-5d101d42e402	35291212-406e-4ce5-873f-e6daa1bccece	\N	Mixed Fride Rice	ITM-818D3B3346	\N	300.0000	t	2026-12-23 09:02:31.31575+00	2026-12-23 09:05:00.882634+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	320.0000	300.0000	0.0000
1885bd5c-4a1a-4198-9bca-50764ead5d80	35291212-406e-4ce5-873f-e6daa1bccece	\N	Sezwan Chicken Fride Rice	ITM-1885BD5C4A	\N	250.0000	t	2026-12-23 09:02:32.863185+00	2026-12-23 09:05:01.644985+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
8da48b11-b489-4a51-bfcb-705343b2c06a	35291212-406e-4ce5-873f-e6daa1bccece	\N	Special Chicken Fride Rice	ITM-8DA48B11B4	\N	300.0000	t	2026-12-23 09:02:33.945294+00	2026-12-23 09:05:02.407004+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	320.0000	300.0000	0.0000
56d9719e-63c9-4033-add4-ffdb3e9da477	18cc5c42-b1c8-451c-b19e-c913999dea7a	\N	Mushroom Fride Rice	ITM-56D9719E63	\N	250.0000	t	2026-12-23 09:03:07.42833+00	2026-12-23 09:05:34.7327+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
f70d98b8-3207-41ff-9760-e652ba2857ac	18cc5c42-b1c8-451c-b19e-c913999dea7a	\N	Veg Fride Rice	ITM-F70D98B832	\N	150.0000	t	2026-12-23 09:03:10.617573+00	2026-12-23 09:05:37.820737+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	170.0000	150.0000	0.0000
5059137a-30e6-49e4-8b12-e7b4331443e4	d0ac3e5e-f6ba-478d-9298-166bda9cce03	\N	Chilli Mushroom	ITM-5059137A30	\N	220.0000	t	2026-12-23 09:03:11.459276+00	2026-12-23 09:05:38.608439+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	240.0000	220.0000	0.0000
2302edd3-7a0b-4619-bacd-78115ddb6531	d0ac3e5e-f6ba-478d-9298-166bda9cce03	\N	Chilli Panner	ITM-2302EDD37A	\N	230.0000	t	2026-12-23 09:03:12.225484+00	2026-12-23 09:05:39.367439+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	250.0000	230.0000	0.0000
dfd7fe78-3063-4949-841d-2454ec9424ed	d0ac3e5e-f6ba-478d-9298-166bda9cce03	\N	Hangaru Panner	ITM-DFD7FE7830	\N	240.0000	t	2026-12-23 09:03:13.000265+00	2026-12-23 09:05:40.12637+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	260.0000	240.0000	0.0000
5a7ec038-e905-45b7-b3ea-73d0021b0349	d0ac3e5e-f6ba-478d-9298-166bda9cce03	\N	Mushroom 65	ITM-5A7EC038E9	\N	240.0000	t	2026-12-23 09:03:13.7608+00	2026-12-23 09:05:40.909971+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	260.0000	240.0000	0.0000
33ef5d04-3bcd-42a9-8c1c-29082d66bf06	d0ac3e5e-f6ba-478d-9298-166bda9cce03	\N	Panner 65	ITM-33EF5D043B	\N	230.0000	t	2026-12-23 09:03:14.529166+00	2026-12-23 09:05:41.683266+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	250.0000	230.0000	0.0000
9322f879-f079-42f8-97a0-7885fde27f68	d0ac3e5e-f6ba-478d-9298-166bda9cce03	\N	Pepper Mushroom	ITM-9322F879F0	\N	230.0000	t	2026-12-23 09:03:15.291724+00	2026-12-23 09:05:42.705358+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	250.0000	230.0000	0.0000
a0f6ff97-6c5d-41d6-a07b-cb82a2cdfa02	4d77c051-80fa-454f-8558-dccc19d9d3e2	\N	Thumps Up 300 ml	ITM-A0F6FF976C	\N	25.0000	t	2026-12-23 09:02:23.67128+00	2026-12-23 09:04:53.228586+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	25.0000	25.0000	0.0000
11336e2b-70e9-41ef-9842-63bf8058829f	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	mutton fry pulav half	ITM-11336E2B70	\N	220.0000	t	2026-12-23 08:03:56.435803+00	2026-12-23 08:05:41.599999+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	240.0000	220.0000	0.0000
75c443f6-f6b9-420d-9786-4da517bdabc1	a13f4d53-b95e-417b-96ab-cc9c687e0b0f	\N	semi gravy joint pulav half	ITM-75C443F6F6	\N	250.0000	t	2026-12-23 08:04:00.482913+00	2026-12-23 08:05:46.262416+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
f7de5b41-ea26-44c1-9904-7a43a84aa5e0	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	CHICKEN LIVER FRY FULL	ITM-F7DE5B41EA	\N	200.0000	t	2026-12-23 08:04:02.392515+00	2026-12-23 08:05:48.594687+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	220.0000	200.0000	0.0000
9db5adcc-733d-44d2-8e8f-3f5af625dafa	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	CHICKEN LOLLIPOPS WET	ITM-9DB5ADCC73	\N	250.0000	t	2026-12-23 08:04:04.485092+00	2026-12-23 08:05:50.909637+00	2	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	270.0000	250.0000	0.0000
0f65f229-d48d-415c-9b5b-090f2b5e9aa3	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	Chicken 65	ITM-0F65F229D4	\N	260.0000	t	2026-12-23 08:04:05.846226+00	2026-12-23 08:05:52.486987+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	280.0000	260.0000	0.0000
b984f4ee-69e5-4e77-ad09-83ce962c46be	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	apollo fish	ITM-B984F4EE69	\N	270.0000	t	2026-12-23 08:04:07.727399+00	2026-12-23 08:05:54.80284+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	290.0000	270.0000	0.0000
96d240ee-3b71-4f45-91e4-1bb24747c484	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	chicken joints 2	ITM-96D240EE3B	\N	170.0000	t	2026-12-23 08:04:09.052811+00	2026-12-23 08:05:56.343782+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	190.0000	170.0000	0.0000
6db8ed4d-9cf5-41d2-b44e-f5c0c400395a	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	chicken wings dry	ITM-6DB8ED4D9C	\N	150.0000	t	2026-12-23 08:04:11.19156+00	2026-12-23 08:05:58.657069+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	170.0000	150.0000	0.0000
61b9a67b-6aa9-41f1-88d6-bb08278ed9d0	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	loose prawns	ITM-61B9A67B6A	\N	290.0000	t	2026-12-23 08:04:19.751817+00	2026-12-23 08:06:06.396055+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	310.0000	290.0000	0.0000
b5aefe07-786c-45d1-8a91-5e38de3057bf	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	matton fry	ITM-B5AEFE0778	\N	300.0000	t	2026-12-23 08:04:20.54182+00	2026-12-23 08:06:07.195254+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	320.0000	300.0000	0.0000
b120aa4c-237c-46ae-b90e-ab772ac0530d	3a4c1bc3-bca8-4900-969c-cbc93db93eda	\N	nettalu fry half	ITM-B120AA4C23	\N	150.0000	t	2026-12-23 08:04:21.870707+00	2026-12-23 08:06:08.737876+00	1	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	170.0000	150.0000	0.0000
\.


--
-- Data for Name: RefreshTokens; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."RefreshTokens" ("Id", "UserId", "TokenHash", "ExpiresAtUtc", "CreatedAtUtc", "RevokedAtUtc", "ReplacedByTokenHash") FROM stdin;
c5536073-ef3f-41d5-8a5a-77e5ed2ed870	33333333-3333-3333-3333-333333333301	97D4CC3DD11074CDAF9EE88334ADE4AEDCC562042F752BF09D89E4CED5215676	2027-01-01 09:54:20.702921+00	2026-12-18 09:54:20.702868+00	\N	\N
cd00dbae-a1e6-4dd0-a368-9a5be86a8021	33333333-3333-3333-3333-333333333301	2B46E3AF387D33C3F7E51316679941182B91B95DDFBF4892525DF8C55F1E3497	2027-01-01 10:11:05.297278+00	2026-12-18 10:11:05.297252+00	\N	\N
708643df-648b-4e47-bbdf-2a0dc6bf3e4a	33333333-3333-3333-3333-333333333301	CB8189AABD6A757F0277CAB3EBCDEC98ACDC6992DA949B2396052B063327CB27	2027-01-01 10:11:05.297274+00	2026-12-18 10:11:05.297246+00	\N	\N
2cd52575-f6cc-465b-a2d6-d16f8bbef4f5	33333333-3333-3333-3333-333333333301	F06714652ED6234B5850028E2B77461DBC0B3DC6185F0BE0D008F5D7B89E6BF4	2027-01-01 10:28:07.585994+00	2026-12-18 10:28:07.585891+00	\N	\N
4eec6eea-e6f6-41ed-8449-c98386bd2e4e	33333333-3333-3333-3333-333333333301	DC1B4869242F0CEC44CDCF8B75A9B245BF35D4FBC6FF5B79E828A977A8EBBDCB	2027-01-01 10:28:07.585919+00	2026-12-18 10:28:07.58589+00	\N	\N
54b94161-135e-4461-a0d8-ec547a1c13e5	33333333-3333-3333-3333-333333333301	44C599B00BD80ED34A4885850A40B82C28443B1B6AE0804BC732087114191904	2027-01-01 10:33:43.310581+00	2026-12-18 10:33:43.310559+00	\N	\N
74fe33fb-eb1d-4ac4-8019-32c2a5231b3c	33333333-3333-3333-3333-333333333301	076AB5A7C21A2CB6F2DDAD67D32D9F50BDAD5097E2A7CF55D6F7AC8B86FDF4F9	2027-01-01 10:33:43.310577+00	2026-12-18 10:33:43.310556+00	\N	\N
b3e5f098-92e1-45e9-953a-cbabef699906	33333333-3333-3333-3333-333333333301	2D403D88F0E97C8B6DF70391FCD060FDF6E1536176DA4DF92042B4C6484EA41D	2027-01-01 10:37:13.390881+00	2026-12-18 10:37:13.390855+00	\N	\N
f825055d-d684-49f0-bef9-d9cd0baa164c	33333333-3333-3333-3333-333333333301	17CB42CFD6E8B744C882C9EB1C3B075400FD5419D493D6F353AE35AB76AC3C8F	2027-01-01 10:37:13.390881+00	2026-12-18 10:37:13.390871+00	\N	\N
614ea48e-752c-4beb-b233-609bc6ac3c2c	33333333-3333-3333-3333-333333333301	46BEEA828A9FEE69D96E77020867E8C8CC660156CF5E22471EBC84CD73F8181B	2027-01-01 10:43:21.036812+00	2026-12-18 10:43:21.036777+00	\N	\N
43f39548-0a3f-428b-bed0-1851347ff12c	33333333-3333-3333-3333-333333333301	3AF5F5DBFCF52880C30022FECBE2A8809C9399E4F9E77C8146CC3A6444FE99C3	2027-01-01 10:43:21.036807+00	2026-12-18 10:43:21.036772+00	\N	\N
8ccefd8b-1949-4471-b9f9-5167791b8b8c	33333333-3333-3333-3333-333333333301	6D5C23691859FD3B218194A2F35E540213F6606ACC586036A3149A55569A5934	2027-01-01 10:46:56.494721+00	2026-12-18 10:46:56.494692+00	\N	\N
e7a8c0f9-e4ee-4680-920c-5c0461420536	33333333-3333-3333-3333-333333333301	B5E57C331A4E9D31FC593CD5D9095E28F9277CE28E1C2DA525B42C609D6A8629	2027-01-01 10:46:56.494726+00	2026-12-18 10:46:56.494696+00	\N	\N
1146f020-e891-412e-a5dd-3d3f0b52801b	33333333-3333-3333-3333-333333333301	D668424F37B1DCE0C6F1BD811CFE61935C29F9431AEE4454BF33A238F4202B75	2027-01-01 10:47:28.81773+00	2026-12-18 10:47:28.817709+00	\N	\N
386cab8b-c62e-46c2-b743-623d414fb2bb	33333333-3333-3333-3333-333333333301	827FF3EE8ED7EAF4BD2E7DFD0411304A3FB6C989C764021F46775AC385109E6A	2027-01-01 10:47:28.817734+00	2026-12-18 10:47:28.817712+00	\N	\N
3d359faf-bc42-4ce3-bd17-229d06b3cc52	33333333-3333-3333-3333-333333333301	9ECAF2803F05B6C860F0D5265B69108DED2755EA4094ED6120B3AC4568E4060A	2027-01-01 10:48:47.275732+00	2026-12-18 10:48:47.275697+00	\N	\N
887604ec-88e4-4da6-9049-1b9cec03bb61	33333333-3333-3333-3333-333333333301	50418387F5C1D6EA1F11A9C3C75D7134FDB91B18D3D34F551B0B6B39D0C96DD0	2027-01-01 10:48:47.275726+00	2026-12-18 10:48:47.275692+00	\N	\N
ad4714e7-d6d5-4eb9-afad-d0b1237f776a	33333333-3333-3333-3333-333333333301	FB66F952C6BFACD7C4D827DF166677FFCBF147A90397B8E2B11CDA94BA823F7E	2027-01-01 10:52:23.8303+00	2026-12-18 10:52:23.830273+00	\N	\N
6659dd32-01c2-430d-90b0-3cb2d055d28f	33333333-3333-3333-3333-333333333301	4B7B9F47D6262EC63B4962DAB709DBFB9FA4C3706C297DBCDB97DF518C11D08E	2027-01-01 10:52:23.830307+00	2026-12-18 10:52:23.830278+00	\N	\N
e26caf39-83cb-44a0-b723-58024c70261e	33333333-3333-3333-3333-333333333301	9C2807482F73E55A9E8DCBC5FA099CD34B041CC402339FE6A09AB431517C63EC	2027-01-01 10:53:15.852817+00	2026-12-18 10:53:15.852754+00	\N	\N
11691e7d-5d87-4d62-ab11-fcbc927f7406	33333333-3333-3333-3333-333333333301	198B8E9794BD5FC89275D57C1572F8DC19BF4D88D07440739B3113806487589D	2027-01-01 10:53:15.852819+00	2026-12-18 10:53:15.852816+00	\N	\N
afafc2e4-0444-47aa-84ef-2143eed95cea	33333333-3333-3333-3333-333333333301	E7AF07B0A0941194535DF62E7E0220744405F50994E67302B7802AEAE3862C8B	2027-01-01 10:54:22.604942+00	2026-12-18 10:54:22.60491+00	\N	\N
05b616d3-d759-4f49-8c7d-8035026eea7f	33333333-3333-3333-3333-333333333301	FB2BEC0CE3BF5C395A38961919CB9C3BFA10535546DAA84E9E918B48C4EE7547	2027-01-01 10:54:22.60495+00	2026-12-18 10:54:22.604922+00	\N	\N
5bc1a412-b4cd-4bc9-a7fb-19eb7ed9ed2a	33333333-3333-3333-3333-333333333301	03A794E0117DA097793AEA91B61CDC09169802797B41FF8BABDEF9135CD91DEA	2027-01-01 10:58:47.92344+00	2026-12-18 10:58:47.92341+00	\N	\N
cfba7d3a-f70c-43dc-890e-fd0518642549	33333333-3333-3333-3333-333333333301	DE5A0712951B9085F6DC4B233A75F25201AB1A87DCADF35140553323989083BE	2027-01-01 10:58:47.923435+00	2026-12-18 10:58:47.923407+00	\N	\N
31d168ac-ce1a-4666-9fbc-581c45fd625d	33333333-3333-3333-3333-333333333301	F2EB3E3478F90FC8ACC9161781704EC225090F8A5B60EDB1B4816C06E50995A4	2027-01-01 11:28:11.026001+00	2026-12-18 11:28:11.026+00	\N	\N
dde67bae-1338-4ed0-ac50-fd47e3f722ee	33333333-3333-3333-3333-333333333301	F94CEF86BC73F3FF51FB9830C4C19ABC1861C0D7C398F033218DC323316B1CAC	2027-01-01 11:28:11.247751+00	2026-12-18 11:28:11.247751+00	\N	\N
35778d2c-75f9-4127-ac0c-ae6fdfc39368	33333333-3333-3333-3333-333333333301	92C692869AA380021F67F23F008BE28AECDEB6F8A536DF67C845EAE3613A263F	2027-01-01 15:45:08.517011+00	2026-12-18 15:45:08.516959+00	\N	\N
3ebedd54-f088-44fe-9fc0-a7038b5beda7	33333333-3333-3333-3333-333333333301	E0CFF644678AA9B5298882D342E065208B32DB45BF61896819B8AF08DC8EF9E6	2027-01-01 15:45:08.517009+00	2026-12-18 15:45:08.516956+00	\N	\N
fe00a979-d98d-4c47-9671-3d34b603e72e	33333333-3333-3333-3333-333333333301	5DD5290BC984814D33265D29092AB03DBA0B866DACEF0687A3DB8FD2659CBA78	2027-01-01 15:45:35.345633+00	2026-12-18 15:45:35.345581+00	\N	\N
8cc5b77a-5103-41fd-98f9-9ae47e6d0170	33333333-3333-3333-3333-333333333301	B628E6FA18539C7996A16A2E8C24D2A8F8C6274018EF554C3BF9A3E7E8C1BEFE	2027-01-01 15:45:35.345636+00	2026-12-18 15:45:35.345584+00	\N	\N
275c4133-3a73-4216-96ce-e33261027fb0	33333333-3333-3333-3333-333333333301	5B8BAE56824EDACD596D380921C1C1457F49F185EA43BAE516D62B9CF31F1811	2027-01-01 15:53:43.582366+00	2026-12-18 15:53:43.582313+00	\N	\N
f36003a9-c207-4d6f-9346-9c02875ac5ff	33333333-3333-3333-3333-333333333301	07F62AF644BEEF16B93D1D1F40B9CE7B03A1A8C4F6E7174B158763409DC3E1F9	2027-01-01 15:53:43.582368+00	2026-12-18 15:53:43.582315+00	\N	\N
d74f476e-eb79-493e-a239-6df70433e5bf	33333333-3333-3333-3333-333333333301	AB5B93D24E512950901DE238DFD4967C17C2640A9B403A6CB11A9FC1585FBEBA	2027-01-02 07:12:19.843145+00	2026-12-19 07:12:19.843101+00	\N	\N
5cc46dcb-7444-43bd-9114-4806c27eb666	33333333-3333-3333-3333-333333333301	6F21C6FDEC0D451D729F5E0970DAA09BFAC8A7D74A64D700A3B2949BF11897CD	2027-01-02 07:12:19.843143+00	2026-12-19 07:12:19.843098+00	\N	\N
5793f518-fb13-433b-acf7-af96445d7885	33333333-3333-3333-3333-333333333301	99466D3AD5939B99B3EBAD0B9247B453C5E3E9680EF6143F7C56DFF5685C9C8E	2027-01-04 13:09:04.385243+00	2026-12-21 13:09:04.385189+00	\N	\N
6295c3be-bfe1-47c4-b55d-b707f7be1c6c	33333333-3333-3333-3333-333333333301	1F0274DED9312322E30D9A110D1AC9CBD7A832149FBD31DAC3DFA83CE287D318	2027-01-04 13:09:04.385245+00	2026-12-21 13:09:04.385191+00	\N	\N
58ec31e7-5111-43ff-9f52-7a0857b21498	33333333-3333-3333-3333-333333333301	91CBF069E1EBC633E26A5D755E885B87C25AF506693FD77E3BA37AD9EFBC6E83	2027-01-06 07:47:04.907929+00	2026-12-23 07:47:04.907878+00	\N	\N
0ceaf60b-cfca-4641-aacf-a9133dfc6c09	33333333-3333-3333-3333-333333333301	2CC2B9ED1F88409DA0A8D42A6BBF793ABDFD90D29A2301CBAAFC0892B0DAB7A5	2027-01-06 07:47:04.907927+00	2026-12-23 07:47:04.907876+00	\N	\N
da21c4d1-5561-4843-a857-f8d47e14521d	33333333-3333-3333-3333-333333333301	0AA6D7DDB7A5A1D629E83A56B4B354F02D99283714D76DEF22FF36F506E167B9	2027-01-06 07:59:27.494387+00	2026-12-23 07:59:27.494387+00	\N	\N
e11161ed-a04c-4f15-a3f2-93d6d742ef5e	33333333-3333-3333-3333-333333333301	B22C99ADB752C904834121E9D29FCB94D18BB7DCFAA7B04EBA66DF70BE30DFF4	2027-01-06 07:59:27.494346+00	2026-12-23 07:59:27.494323+00	\N	\N
d47d2dc3-6a65-45e4-a439-a18e155ca541	33333333-3333-3333-3333-333333333301	D665370EEC6A8DA45555E56DC97D7033EE7C72B760EBF86D97555E41CE18AF71	2027-01-06 08:03:25.370243+00	2026-12-23 08:03:25.370184+00	\N	\N
cb64a828-08ed-44a2-a47c-75259b73cd2f	33333333-3333-3333-3333-333333333301	2F33DB7DABBA082C3E35DCF157893739E0640FECC5F7934BB9E9A161D6A57DAD	2027-01-06 08:03:25.370245+00	2026-12-23 08:03:25.370187+00	\N	\N
0cbedb92-239c-473d-844d-a9fe844581cd	33333333-3333-3333-3333-333333333301	66FBCBCB7B8EDDE8268A948D799E6C4EE4CFB23F0301E3AF4C22008D2F451FF8	2027-01-06 08:05:21.202758+00	2026-12-23 08:05:21.202708+00	\N	\N
3dd64123-1ac1-4647-9991-bc2c1c44cb5b	33333333-3333-3333-3333-333333333301	B1442DAC32C8994598CCE96B781A900252AC59034BC43BB5E7A157F7C39F131A	2027-01-06 08:05:21.20276+00	2026-12-23 08:05:21.20271+00	\N	\N
f7d94d97-6828-484a-90c6-2e77e5b28aa9	33333333-3333-3333-3333-333333333301	E6372CCD093EF34AFF3DEAB19423F765E86F53BD1C3F9071696A1705A2AF88D1	2027-01-06 08:58:05.440965+00	2026-12-23 08:58:05.440913+00	\N	\N
a5f837cb-c11d-4491-ad3f-07f33862e99a	33333333-3333-3333-3333-333333333301	C075FD11E31F44EC3D19796B628F9A4B9EE4FA4318984C54DDF69BF5E5D3148D	2027-01-06 08:58:05.440963+00	2026-12-23 08:58:05.44091+00	\N	\N
bf164f92-e7a5-41ff-ba03-0e5276ac82b3	33333333-3333-3333-3333-333333333301	0D8370F65D5519C49833B5AB9B833E1DDBD3EB022EEAC4AAB676023FB22AD743	2027-01-06 09:01:03.278063+00	2026-12-23 09:01:03.277985+00	\N	\N
0ee8792c-0b99-44c3-9429-1477a9b3e25e	33333333-3333-3333-3333-333333333301	2E39A49CA4F003EA5CF7A476D0B3EA16E76F29CFAF5B8E867531877B2BB4AD0F	2027-01-06 09:01:03.278066+00	2026-12-23 09:01:03.27799+00	\N	\N
c0a315dc-c8ee-4f85-83c0-48a5b71b5bf4	33333333-3333-3333-3333-333333333301	811AC64E5215DB52D20AF8F919D99E47161BA8250D450C75BD8D2732A5B48BC3	2027-01-06 09:04:40.531757+00	2026-12-23 09:04:40.531705+00	\N	\N
27403915-5c3d-40de-8d70-0455404b944c	33333333-3333-3333-3333-333333333301	82665BD0F88B494FFFBCB86EA872E626E9A8D8EA0CDA61F75B3619BEF9241584	2027-01-06 09:04:40.531754+00	2026-12-23 09:04:40.531702+00	\N	\N
83c5d31b-9da3-43ca-898e-a78987a31d51	33333333-3333-3333-3333-333333333301	4C053C4E566F95C31EEACEAB8EDC9799BBFCAA8C91787D678DA1AEE66A881548	2027-01-06 09:23:21.257838+00	2026-12-23 09:23:21.257783+00	\N	\N
44b8852d-9644-4410-946a-49926146e1cc	33333333-3333-3333-3333-333333333301	F4E4D2E723BDB580F292C2CC7528DC821A27BAE77F951BEA4EAB945511F6F1E5	2027-01-06 09:23:21.25784+00	2026-12-23 09:23:21.257786+00	\N	\N
6838bbec-9221-4089-912b-7322babcc5ab	33333333-3333-3333-3333-333333333301	B9DFD2A9F7BEAB29618D952E46B568F6C46BA3B410C1FA2478A3A6C23142A475	2027-01-06 10:43:46.904938+00	2026-12-23 10:43:46.904888+00	\N	\N
f2b7e6d8-921d-4960-8ca3-51c121e01caf	33333333-3333-3333-3333-333333333301	222AD0079FA477B3B494D09D7D1C2F43155F8C5984155A6C54A4F52168AB6C33	2027-01-06 10:43:46.90494+00	2026-12-23 10:43:46.904891+00	\N	\N
7e162953-f5af-4e8a-8c41-dc079b1c8e0f	33333333-3333-3333-3333-333333333301	527ABA6203BA82980C736C66F5D6252F5FF8108F11C19C292A25EC72CD9F67F6	2027-01-06 11:44:56.848616+00	2026-12-23 11:44:56.848555+00	\N	\N
fbf52ad6-9119-4548-a55f-ab088ed11181	33333333-3333-3333-3333-333333333301	B925A5E405F20DAF5C377AE283774D1BCB8AC708794C906745E16978AC1988E6	2027-01-06 11:44:56.84862+00	2026-12-23 11:44:56.848559+00	\N	\N
4bfad229-daa9-4667-b469-9349c286b7a0	33333333-3333-3333-3333-333333333301	E291AACE9EE0D6EC3B00CC9B7E6A91670CDADE2B2120A325C26623BC81B973DB	2027-01-06 12:29:31.554088+00	2026-12-23 12:29:31.554041+00	\N	\N
0a11fc4d-76ce-44a8-987a-2f221c6a75ce	33333333-3333-3333-3333-333333333301	821651E2DA1BC5C49A6FC7B6AF1E0B5EE7B3B2C46296CAC2AA620FB400941731	2027-01-06 12:29:31.554085+00	2026-12-23 12:29:31.554038+00	\N	\N
e27de4d5-16bd-47bf-8437-d5c1bc68c21a	33333333-3333-3333-3333-333333333301	3249691F73C4B522A342EBB5F05A70FEACEF1C41E8D8827E5B182C3A85E4B8F5	2027-01-06 15:29:29.382606+00	2026-12-23 15:29:29.38254+00	\N	\N
7250b402-1f87-4806-aca6-248a2eef3b6a	33333333-3333-3333-3333-333333333301	290921EFF45384F2D5BE93A63487CF5E8A1B1D4B52849B798A40FD903FA731DE	2027-01-06 15:29:29.382628+00	2026-12-23 15:29:29.382561+00	\N	\N
60328c54-ae5f-4873-81de-aaab65027396	33333333-3333-3333-3333-333333333301	F5F330011007D552F7ACD734221A4026A673018F1071CD563356BE73D038F5EC	2027-01-07 07:10:02.913476+00	2026-12-24 07:10:02.913422+00	\N	\N
f825e892-e771-4977-8293-6a1a346ae3d8	33333333-3333-3333-3333-333333333301	2F07FF727D739AB85979F44B4A68AD782FD03100CEEE98662D9786AFFAF78EE0	2027-01-07 07:10:02.913474+00	2026-12-24 07:10:02.91342+00	\N	\N
be0314b3-7c52-4a29-add0-b5458da46e25	33333333-3333-3333-3333-333333333301	82A9C326815B9A29EEACC05A0B8D5F879167261B81910323D81FEAB036F0373C	2027-01-07 08:37:47.873867+00	2026-12-24 08:37:47.873809+00	\N	\N
f439be3b-7c4e-4f05-9f26-451bfe87e97f	33333333-3333-3333-3333-333333333301	846BF3E2196C430AE61FCC97133BE3A4714A26AA615C81357F68C35F21CBB644	2027-01-07 08:37:48.141751+00	2026-12-24 08:37:48.141751+00	\N	\N
303fc441-891e-4f98-93b1-a0af24e0ba4e	33333333-3333-3333-3333-333333333301	CD33A52EC999FF609F1D98CB3D4998CD7EA1FB45DB81EF90D5AEE441BEA897DA	2027-01-07 08:42:59.530532+00	2026-12-24 08:42:59.53051+00	\N	\N
4148d3cf-323b-4705-9c3a-4098b8e17c65	33333333-3333-3333-3333-333333333301	F77F41F3820B511A4F2997140DC128F737812401AAAE8FE1258E64D3A3025618	2027-01-07 08:43:00.692773+00	2026-12-24 08:43:00.692772+00	\N	\N
53825b6a-2d93-4c1b-97eb-fcdbb0d99951	33333333-3333-3333-3333-333333333301	E89C8044166FAE397CA5D555CDBD94011D03BC16F407D38B8A16DE4DD0ACB0CC	2027-01-07 12:26:43.107429+00	2026-12-24 12:26:43.107364+00	\N	\N
7098fcea-e442-40e3-8f68-fdacfc8a0b0c	33333333-3333-3333-3333-333333333301	8D9A4E738AFCB1EAEB8B80613ABA2FF18700ADA730E1DF66914B4F6AE04F0635	2027-01-07 12:26:43.107448+00	2026-12-24 12:26:43.107383+00	\N	\N
97e6f131-2043-49f2-a801-c54395c85727	33333333-3333-3333-3333-333333333301	B24CF8B2B60B199F2D92A5085B6AE64AABFC3E724E134981FC92A8818121D3C2	2027-01-07 12:29:07.031982+00	2026-12-24 12:29:07.031926+00	\N	\N
6c588f73-28f7-439f-a922-415e931dcbad	33333333-3333-3333-3333-333333333301	E24D98DD7639126946D5204112435A2457545CBE407023480CD42897DE9F99F1	2027-01-07 12:29:07.031984+00	2026-12-24 12:29:07.03193+00	\N	\N
75cbc3e7-17ee-4cf7-b721-2135f0802a1e	33333333-3333-3333-3333-333333333301	68E3FFF34C210FC2A97885F178DE0B289BCCC381A36799FAA21624060413F72C	2027-01-07 12:29:07.031987+00	2026-12-24 12:29:07.031933+00	\N	\N
\.


--
-- Data for Name: RolePermissions; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."RolePermissions" ("RoleId", "PermissionId") FROM stdin;
44444444-4444-4444-4444-444444444401	17f0f1bf-9a18-4c82-a453-8cfb14df6fe4
44444444-4444-4444-4444-444444444401	1d5533f3-a9fb-4ad5-9a72-981c77362c4f
44444444-4444-4444-4444-444444444401	267d7713-ad11-4c95-91d2-78da96a599a8
44444444-4444-4444-4444-444444444401	3b38f698-a073-41b6-b25e-b5bfa33567e6
44444444-4444-4444-4444-444444444401	6842e727-e0d3-42e6-aadf-a6055be44aa1
44444444-4444-4444-4444-444444444401	6c804db3-d8ec-4769-9f23-69f5ad8c4b20
44444444-4444-4444-4444-444444444401	78ac631f-b907-414b-88db-37ca2219806e
44444444-4444-4444-4444-444444444401	7d6d05f7-c997-41f0-8f16-3fc1b7b0e7fa
44444444-4444-4444-4444-444444444401	9436d6d1-15bf-4fb3-bd7c-33c43abead6a
44444444-4444-4444-4444-444444444401	94bb2563-f0b6-46e2-bd98-0bed198c2d1c
44444444-4444-4444-4444-444444444401	b6498785-b0f6-450f-adca-a415df714c5e
44444444-4444-4444-4444-444444444401	c84a316b-0b63-4b4b-9e14-691036b50942
44444444-4444-4444-4444-444444444401	cd955f8b-946f-4c66-aed0-c5483d820bec
\.


--
-- Data for Name: Roles; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Roles" ("Id", "Name", "Description", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId") FROM stdin;
44444444-4444-4444-4444-444444444401	Administrator	Full access	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0	11111111-1111-1111-1111-111111111101
\.


--
-- Data for Name: SyncInbox; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."SyncInbox" ("Id", "MessageId", "Source", "PayloadJson", "ReceivedAtUtc", "ProcessedAtUtc", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: SyncOutbox; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."SyncOutbox" ("Id", "AggregateType", "AggregateId", "EventType", "PayloadJson", "IdempotencyKey", "ProcessedAtUtc", "AttemptCount", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: TaxClassifications; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."TaxClassifications" ("Id", "Code", "Name", "CgstRate", "SgstRate", "IgstRate", "CessRate", "IsInclusive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId", "DefaultHsnSac", "IsLegalClassificationLocked", "SupplyCategory") FROM stdin;
77777777-7777-7777-7777-777777777701	GST5	GST 5%	2.500000	2.500000	5.000000	0.000000	f	2026-12-18 09:54:19.866736+00	2026-12-18 09:54:19.866736+00	0	0	11111111-1111-1111-1111-111111111101	22222222-2222-2222-2222-222222222201	996331	t	0
\.


--
-- Data for Name: Terminal; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Terminal" ("Id", "DeviceId", "Name", "TerminalNumber", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: Terminals; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Terminals" ("Id", "DeviceId", "Name", "TerminalNumber", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId", "BranchId") FROM stdin;
\.


--
-- Data for Name: UserRoles; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."UserRoles" ("UserId", "RoleId") FROM stdin;
33333333-3333-3333-3333-333333333301	44444444-4444-4444-4444-444444444401
\.


--
-- Data for Name: Users; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."Users" ("Id", "BranchId", "Email", "DisplayName", "PasswordHash", "IsActive", "CreatedAtUtc", "UpdatedAtUtc", "Version", "SyncStatus", "OrganizationId") FROM stdin;
33333333-3333-3333-3333-333333333301	22222222-2222-2222-2222-222222222201	admin@chittibabu.in	Administrator	$2a$11$Za.8kdQdlLxRPIGtZ8S01es.tXLoQTfpqlIGse4ozuzRDYzeZAfxW	t	2026-12-18 09:54:16.596777+00	2026-12-18 09:54:16.596777+00	0	0	11111111-1111-1111-1111-111111111101
\.


--
-- Data for Name: __EFMigrationsHistory; Type: TABLE DATA; Schema: public; Owner: -
--

COPY public."__EFMigrationsHistory" ("MigrationId", "ProductVersion") FROM stdin;
20261205104746_InitialCloud	10.0.15
20261205104753_InitialBranch	10.0.15
20261212103038_ProductDualPricing	10.0.15
20261218094407_AddBillTokenNumber	10.0.15
\.


--
-- Name: account account_pkey; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.account
    ADD CONSTRAINT account_pkey PRIMARY KEY (id);


--
-- Name: invitation invitation_pkey; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.invitation
    ADD CONSTRAINT invitation_pkey PRIMARY KEY (id);


--
-- Name: jwks jwks_pkey; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.jwks
    ADD CONSTRAINT jwks_pkey PRIMARY KEY (id);


--
-- Name: member member_pkey; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.member
    ADD CONSTRAINT member_pkey PRIMARY KEY (id);


--
-- Name: organization organization_pkey; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.organization
    ADD CONSTRAINT organization_pkey PRIMARY KEY (id);


--
-- Name: organization organization_slug_key; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.organization
    ADD CONSTRAINT organization_slug_key UNIQUE (slug);


--
-- Name: project_config project_config_endpoint_id_key; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.project_config
    ADD CONSTRAINT project_config_endpoint_id_key UNIQUE (endpoint_id);


--
-- Name: project_config project_config_pkey; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.project_config
    ADD CONSTRAINT project_config_pkey PRIMARY KEY (id);


--
-- Name: session session_pkey; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.session
    ADD CONSTRAINT session_pkey PRIMARY KEY (id);


--
-- Name: session session_token_key; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.session
    ADD CONSTRAINT session_token_key UNIQUE (token);


--
-- Name: user user_email_key; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth."user"
    ADD CONSTRAINT user_email_key UNIQUE (email);


--
-- Name: user user_pkey; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth."user"
    ADD CONSTRAINT user_pkey PRIMARY KEY (id);


--
-- Name: verification verification_pkey; Type: CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.verification
    ADD CONSTRAINT verification_pkey PRIMARY KEY (id);


--
-- Name: AuditLogs PK_AuditLogs; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."AuditLogs"
    ADD CONSTRAINT "PK_AuditLogs" PRIMARY KEY ("Id");


--
-- Name: BillItems PK_BillItems; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."BillItems"
    ADD CONSTRAINT "PK_BillItems" PRIMARY KEY ("Id");


--
-- Name: Bills PK_Bills; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Bills"
    ADD CONSTRAINT "PK_Bills" PRIMARY KEY ("Id");


--
-- Name: BranchGstSettings PK_BranchGstSettings; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."BranchGstSettings"
    ADD CONSTRAINT "PK_BranchGstSettings" PRIMARY KEY ("Id");


--
-- Name: BranchReportingSettings PK_BranchReportingSettings; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."BranchReportingSettings"
    ADD CONSTRAINT "PK_BranchReportingSettings" PRIMARY KEY ("Id");


--
-- Name: Branches PK_Branches; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Branches"
    ADD CONSTRAINT "PK_Branches" PRIMARY KEY ("Id");


--
-- Name: Categories PK_Categories; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Categories"
    ADD CONSTRAINT "PK_Categories" PRIMARY KEY ("Id");


--
-- Name: Devices PK_Devices; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Devices"
    ADD CONSTRAINT "PK_Devices" PRIMARY KEY ("Id");


--
-- Name: DiningTables PK_DiningTables; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."DiningTables"
    ADD CONSTRAINT "PK_DiningTables" PRIMARY KEY ("Id");


--
-- Name: Expenses PK_Expenses; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Expenses"
    ADD CONSTRAINT "PK_Expenses" PRIMARY KEY ("Id");


--
-- Name: InvoiceTemplateAssignments PK_InvoiceTemplateAssignments; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."InvoiceTemplateAssignments"
    ADD CONSTRAINT "PK_InvoiceTemplateAssignments" PRIMARY KEY ("Id");


--
-- Name: InvoiceTemplates PK_InvoiceTemplates; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."InvoiceTemplates"
    ADD CONSTRAINT "PK_InvoiceTemplates" PRIMARY KEY ("Id");


--
-- Name: KitchenStations PK_KitchenStations; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KitchenStations"
    ADD CONSTRAINT "PK_KitchenStations" PRIMARY KEY ("Id");


--
-- Name: KotTicketItems PK_KotTicketItems; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KotTicketItems"
    ADD CONSTRAINT "PK_KotTicketItems" PRIMARY KEY ("Id");


--
-- Name: KotTickets PK_KotTickets; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KotTickets"
    ADD CONSTRAINT "PK_KotTickets" PRIMARY KEY ("Id");


--
-- Name: OrderItems PK_OrderItems; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OrderItems"
    ADD CONSTRAINT "PK_OrderItems" PRIMARY KEY ("Id");


--
-- Name: Orders PK_Orders; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Orders"
    ADD CONSTRAINT "PK_Orders" PRIMARY KEY ("Id");


--
-- Name: Organizations PK_Organizations; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Organizations"
    ADD CONSTRAINT "PK_Organizations" PRIMARY KEY ("Id");


--
-- Name: Payments PK_Payments; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Payments"
    ADD CONSTRAINT "PK_Payments" PRIMARY KEY ("Id");


--
-- Name: Permissions PK_Permissions; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Permissions"
    ADD CONSTRAINT "PK_Permissions" PRIMARY KEY ("Id");


--
-- Name: PrintJobs PK_PrintJobs; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PrintJobs"
    ADD CONSTRAINT "PK_PrintJobs" PRIMARY KEY ("Id");


--
-- Name: Printers PK_Printers; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Printers"
    ADD CONSTRAINT "PK_Printers" PRIMARY KEY ("Id");


--
-- Name: ProductVariants PK_ProductVariants; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ProductVariants"
    ADD CONSTRAINT "PK_ProductVariants" PRIMARY KEY ("Id");


--
-- Name: Products PK_Products; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Products"
    ADD CONSTRAINT "PK_Products" PRIMARY KEY ("Id");


--
-- Name: RefreshTokens PK_RefreshTokens; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."RefreshTokens"
    ADD CONSTRAINT "PK_RefreshTokens" PRIMARY KEY ("Id");


--
-- Name: RolePermissions PK_RolePermissions; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."RolePermissions"
    ADD CONSTRAINT "PK_RolePermissions" PRIMARY KEY ("RoleId", "PermissionId");


--
-- Name: Roles PK_Roles; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Roles"
    ADD CONSTRAINT "PK_Roles" PRIMARY KEY ("Id");


--
-- Name: SyncInbox PK_SyncInbox; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SyncInbox"
    ADD CONSTRAINT "PK_SyncInbox" PRIMARY KEY ("Id");


--
-- Name: SyncOutbox PK_SyncOutbox; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."SyncOutbox"
    ADD CONSTRAINT "PK_SyncOutbox" PRIMARY KEY ("Id");


--
-- Name: TaxClassifications PK_TaxClassifications; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."TaxClassifications"
    ADD CONSTRAINT "PK_TaxClassifications" PRIMARY KEY ("Id");


--
-- Name: Terminal PK_Terminal; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Terminal"
    ADD CONSTRAINT "PK_Terminal" PRIMARY KEY ("Id");


--
-- Name: Terminals PK_Terminals; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Terminals"
    ADD CONSTRAINT "PK_Terminals" PRIMARY KEY ("Id");


--
-- Name: UserRoles PK_UserRoles; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserRoles"
    ADD CONSTRAINT "PK_UserRoles" PRIMARY KEY ("UserId", "RoleId");


--
-- Name: Users PK_Users; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "PK_Users" PRIMARY KEY ("Id");


--
-- Name: __EFMigrationsHistory PK___EFMigrationsHistory; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."__EFMigrationsHistory"
    ADD CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId");


--
-- Name: account_userId_idx; Type: INDEX; Schema: neon_auth; Owner: -
--

CREATE INDEX "account_userId_idx" ON neon_auth.account USING btree ("userId");


--
-- Name: invitation_email_idx; Type: INDEX; Schema: neon_auth; Owner: -
--

CREATE INDEX invitation_email_idx ON neon_auth.invitation USING btree (email);


--
-- Name: invitation_organizationId_idx; Type: INDEX; Schema: neon_auth; Owner: -
--

CREATE INDEX "invitation_organizationId_idx" ON neon_auth.invitation USING btree ("organizationId");


--
-- Name: member_organizationId_idx; Type: INDEX; Schema: neon_auth; Owner: -
--

CREATE INDEX "member_organizationId_idx" ON neon_auth.member USING btree ("organizationId");


--
-- Name: member_userId_idx; Type: INDEX; Schema: neon_auth; Owner: -
--

CREATE INDEX "member_userId_idx" ON neon_auth.member USING btree ("userId");


--
-- Name: session_userId_idx; Type: INDEX; Schema: neon_auth; Owner: -
--

CREATE INDEX "session_userId_idx" ON neon_auth.session USING btree ("userId");


--
-- Name: verification_identifier_idx; Type: INDEX; Schema: neon_auth; Owner: -
--

CREATE INDEX verification_identifier_idx ON neon_auth.verification USING btree (identifier);


--
-- Name: IX_AuditLogs_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_AuditLogs_OrganizationId" ON public."AuditLogs" USING btree ("OrganizationId");


--
-- Name: IX_AuditLogs_OrganizationId_BranchId_CreatedAtUtc; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_AuditLogs_OrganizationId_BranchId_CreatedAtUtc" ON public."AuditLogs" USING btree ("OrganizationId", "BranchId", "CreatedAtUtc");


--
-- Name: IX_AuditLogs_OrganizationId_CreatedAtUtc; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_AuditLogs_OrganizationId_CreatedAtUtc" ON public."AuditLogs" USING btree ("OrganizationId", "CreatedAtUtc");


--
-- Name: IX_BillItems_BillId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_BillItems_BillId" ON public."BillItems" USING btree ("BillId");


--
-- Name: IX_BillItems_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_BillItems_OrganizationId" ON public."BillItems" USING btree ("OrganizationId");


--
-- Name: IX_BillItems_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_BillItems_OrganizationId_BranchId" ON public."BillItems" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_Bills_BranchId_BillNumber; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_Bills_BranchId_BillNumber" ON public."Bills" USING btree ("BranchId", "BillNumber");


--
-- Name: IX_Bills_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Bills_OrganizationId" ON public."Bills" USING btree ("OrganizationId");


--
-- Name: IX_Bills_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Bills_OrganizationId_BranchId" ON public."Bills" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_BranchGstSettings_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_BranchGstSettings_BranchId" ON public."BranchGstSettings" USING btree ("BranchId");


--
-- Name: IX_BranchGstSettings_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_BranchGstSettings_OrganizationId" ON public."BranchGstSettings" USING btree ("OrganizationId");


--
-- Name: IX_BranchGstSettings_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_BranchGstSettings_OrganizationId_BranchId" ON public."BranchGstSettings" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_BranchReportingSettings_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_BranchReportingSettings_BranchId" ON public."BranchReportingSettings" USING btree ("BranchId");


--
-- Name: IX_BranchReportingSettings_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_BranchReportingSettings_OrganizationId" ON public."BranchReportingSettings" USING btree ("OrganizationId");


--
-- Name: IX_BranchReportingSettings_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_BranchReportingSettings_OrganizationId_BranchId" ON public."BranchReportingSettings" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_Branches_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Branches_OrganizationId" ON public."Branches" USING btree ("OrganizationId");


--
-- Name: IX_Branches_OrganizationId_Code; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_Branches_OrganizationId_Code" ON public."Branches" USING btree ("OrganizationId", "Code");


--
-- Name: IX_Categories_BranchId_Name; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Categories_BranchId_Name" ON public."Categories" USING btree ("BranchId", "Name");


--
-- Name: IX_Categories_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Categories_OrganizationId" ON public."Categories" USING btree ("OrganizationId");


--
-- Name: IX_Categories_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Categories_OrganizationId_BranchId" ON public."Categories" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_Devices_BranchId_DeviceKey; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_Devices_BranchId_DeviceKey" ON public."Devices" USING btree ("BranchId", "DeviceKey");


--
-- Name: IX_Devices_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Devices_OrganizationId" ON public."Devices" USING btree ("OrganizationId");


--
-- Name: IX_Devices_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Devices_OrganizationId_BranchId" ON public."Devices" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_Devices_OrganizationId_BranchId_DeviceKey; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_Devices_OrganizationId_BranchId_DeviceKey" ON public."Devices" USING btree ("OrganizationId", "BranchId", "DeviceKey");


--
-- Name: IX_DiningTables_BranchId_Name; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_DiningTables_BranchId_Name" ON public."DiningTables" USING btree ("BranchId", "Name");


--
-- Name: IX_DiningTables_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_DiningTables_OrganizationId" ON public."DiningTables" USING btree ("OrganizationId");


--
-- Name: IX_DiningTables_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_DiningTables_OrganizationId_BranchId" ON public."DiningTables" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_Expenses_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Expenses_OrganizationId" ON public."Expenses" USING btree ("OrganizationId");


--
-- Name: IX_Expenses_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Expenses_OrganizationId_BranchId" ON public."Expenses" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_InvoiceTemplateAssignments_BranchId_OrderType_IsActive; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_InvoiceTemplateAssignments_BranchId_OrderType_IsActive" ON public."InvoiceTemplateAssignments" USING btree ("BranchId", "OrderType", "IsActive");


--
-- Name: IX_InvoiceTemplateAssignments_InvoiceTemplateId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_InvoiceTemplateAssignments_InvoiceTemplateId" ON public."InvoiceTemplateAssignments" USING btree ("InvoiceTemplateId");


--
-- Name: IX_InvoiceTemplateAssignments_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_InvoiceTemplateAssignments_OrganizationId" ON public."InvoiceTemplateAssignments" USING btree ("OrganizationId");


--
-- Name: IX_InvoiceTemplateAssignments_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_InvoiceTemplateAssignments_OrganizationId_BranchId" ON public."InvoiceTemplateAssignments" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_InvoiceTemplates_BranchId_Name_TemplateVersion; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_InvoiceTemplates_BranchId_Name_TemplateVersion" ON public."InvoiceTemplates" USING btree ("BranchId", "Name", "TemplateVersion");


--
-- Name: IX_InvoiceTemplates_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_InvoiceTemplates_OrganizationId" ON public."InvoiceTemplates" USING btree ("OrganizationId");


--
-- Name: IX_InvoiceTemplates_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_InvoiceTemplates_OrganizationId_BranchId" ON public."InvoiceTemplates" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_KitchenStations_BranchId_Code; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_KitchenStations_BranchId_Code" ON public."KitchenStations" USING btree ("BranchId", "Code");


--
-- Name: IX_KitchenStations_DefaultPrinterId1; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_KitchenStations_DefaultPrinterId1" ON public."KitchenStations" USING btree ("DefaultPrinterId1");


--
-- Name: IX_KitchenStations_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_KitchenStations_OrganizationId" ON public."KitchenStations" USING btree ("OrganizationId");


--
-- Name: IX_KitchenStations_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_KitchenStations_OrganizationId_BranchId" ON public."KitchenStations" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_KotTicketItems_KotTicketId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_KotTicketItems_KotTicketId" ON public."KotTicketItems" USING btree ("KotTicketId");


--
-- Name: IX_KotTicketItems_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_KotTicketItems_OrganizationId" ON public."KotTicketItems" USING btree ("OrganizationId");


--
-- Name: IX_KotTicketItems_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_KotTicketItems_OrganizationId_BranchId" ON public."KotTicketItems" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_KotTickets_BranchId_TicketNumber; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_KotTickets_BranchId_TicketNumber" ON public."KotTickets" USING btree ("BranchId", "TicketNumber");


--
-- Name: IX_KotTickets_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_KotTickets_OrganizationId" ON public."KotTickets" USING btree ("OrganizationId");


--
-- Name: IX_KotTickets_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_KotTickets_OrganizationId_BranchId" ON public."KotTickets" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_OrderItems_OrderId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_OrderItems_OrderId" ON public."OrderItems" USING btree ("OrderId");


--
-- Name: IX_OrderItems_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_OrderItems_OrganizationId" ON public."OrderItems" USING btree ("OrganizationId");


--
-- Name: IX_OrderItems_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_OrderItems_OrganizationId_BranchId" ON public."OrderItems" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_Orders_BranchId_OrderNumber; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_Orders_BranchId_OrderNumber" ON public."Orders" USING btree ("BranchId", "OrderNumber");


--
-- Name: IX_Orders_DiningTableId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Orders_DiningTableId" ON public."Orders" USING btree ("DiningTableId");


--
-- Name: IX_Orders_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Orders_OrganizationId" ON public."Orders" USING btree ("OrganizationId");


--
-- Name: IX_Orders_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Orders_OrganizationId_BranchId" ON public."Orders" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_Organizations_Code; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_Organizations_Code" ON public."Organizations" USING btree ("Code");


--
-- Name: IX_Payments_BillId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Payments_BillId" ON public."Payments" USING btree ("BillId");


--
-- Name: IX_Payments_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Payments_OrganizationId" ON public."Payments" USING btree ("OrganizationId");


--
-- Name: IX_Payments_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Payments_OrganizationId_BranchId" ON public."Payments" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_Permissions_Code; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_Permissions_Code" ON public."Permissions" USING btree ("Code");


--
-- Name: IX_PrintJobs_BranchId_IdempotencyKey; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_PrintJobs_BranchId_IdempotencyKey" ON public."PrintJobs" USING btree ("BranchId", "IdempotencyKey");


--
-- Name: IX_PrintJobs_BranchId_Status_CreatedAtUtc; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_PrintJobs_BranchId_Status_CreatedAtUtc" ON public."PrintJobs" USING btree ("BranchId", "Status", "CreatedAtUtc");


--
-- Name: IX_PrintJobs_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_PrintJobs_OrganizationId" ON public."PrintJobs" USING btree ("OrganizationId");


--
-- Name: IX_PrintJobs_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_PrintJobs_OrganizationId_BranchId" ON public."PrintJobs" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_PrintJobs_PrinterId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_PrintJobs_PrinterId" ON public."PrintJobs" USING btree ("PrinterId");


--
-- Name: IX_Printers_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Printers_OrganizationId" ON public."Printers" USING btree ("OrganizationId");


--
-- Name: IX_Printers_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Printers_OrganizationId_BranchId" ON public."Printers" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_ProductVariants_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_ProductVariants_OrganizationId" ON public."ProductVariants" USING btree ("OrganizationId");


--
-- Name: IX_ProductVariants_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_ProductVariants_OrganizationId_BranchId" ON public."ProductVariants" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_ProductVariants_ProductId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_ProductVariants_ProductId" ON public."ProductVariants" USING btree ("ProductId");


--
-- Name: IX_Products_BranchId_Sku; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Products_BranchId_Sku" ON public."Products" USING btree ("BranchId", "Sku");


--
-- Name: IX_Products_CategoryId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Products_CategoryId" ON public."Products" USING btree ("CategoryId");


--
-- Name: IX_Products_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Products_OrganizationId" ON public."Products" USING btree ("OrganizationId");


--
-- Name: IX_Products_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Products_OrganizationId_BranchId" ON public."Products" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_Products_TaxClassificationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Products_TaxClassificationId" ON public."Products" USING btree ("TaxClassificationId");


--
-- Name: IX_RefreshTokens_TokenHash; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_RefreshTokens_TokenHash" ON public."RefreshTokens" USING btree ("TokenHash");


--
-- Name: IX_RefreshTokens_UserId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_RefreshTokens_UserId" ON public."RefreshTokens" USING btree ("UserId");


--
-- Name: IX_RolePermissions_PermissionId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_RolePermissions_PermissionId" ON public."RolePermissions" USING btree ("PermissionId");


--
-- Name: IX_Roles_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Roles_OrganizationId" ON public."Roles" USING btree ("OrganizationId");


--
-- Name: IX_Roles_OrganizationId_Name; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_Roles_OrganizationId_Name" ON public."Roles" USING btree ("OrganizationId", "Name");


--
-- Name: IX_SyncInbox_BranchId_MessageId; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_SyncInbox_BranchId_MessageId" ON public."SyncInbox" USING btree ("BranchId", "MessageId");


--
-- Name: IX_SyncInbox_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_SyncInbox_OrganizationId" ON public."SyncInbox" USING btree ("OrganizationId");


--
-- Name: IX_SyncInbox_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_SyncInbox_OrganizationId_BranchId" ON public."SyncInbox" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_SyncOutbox_BranchId_IdempotencyKey; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_SyncOutbox_BranchId_IdempotencyKey" ON public."SyncOutbox" USING btree ("BranchId", "IdempotencyKey");


--
-- Name: IX_SyncOutbox_BranchId_ProcessedAtUtc; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_SyncOutbox_BranchId_ProcessedAtUtc" ON public."SyncOutbox" USING btree ("BranchId", "ProcessedAtUtc");


--
-- Name: IX_SyncOutbox_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_SyncOutbox_OrganizationId" ON public."SyncOutbox" USING btree ("OrganizationId");


--
-- Name: IX_SyncOutbox_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_SyncOutbox_OrganizationId_BranchId" ON public."SyncOutbox" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_TaxClassifications_BranchId_Code; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_TaxClassifications_BranchId_Code" ON public."TaxClassifications" USING btree ("BranchId", "Code");


--
-- Name: IX_TaxClassifications_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_TaxClassifications_OrganizationId" ON public."TaxClassifications" USING btree ("OrganizationId");


--
-- Name: IX_TaxClassifications_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_TaxClassifications_OrganizationId_BranchId" ON public."TaxClassifications" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_Terminal_DeviceId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Terminal_DeviceId" ON public."Terminal" USING btree ("DeviceId");


--
-- Name: IX_Terminals_BranchId_TerminalNumber; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_Terminals_BranchId_TerminalNumber" ON public."Terminals" USING btree ("BranchId", "TerminalNumber");


--
-- Name: IX_Terminals_DeviceId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Terminals_DeviceId" ON public."Terminals" USING btree ("DeviceId");


--
-- Name: IX_Terminals_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Terminals_OrganizationId" ON public."Terminals" USING btree ("OrganizationId");


--
-- Name: IX_Terminals_OrganizationId_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Terminals_OrganizationId_BranchId" ON public."Terminals" USING btree ("OrganizationId", "BranchId");


--
-- Name: IX_UserRoles_RoleId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_UserRoles_RoleId" ON public."UserRoles" USING btree ("RoleId");


--
-- Name: IX_Users_BranchId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Users_BranchId" ON public."Users" USING btree ("BranchId");


--
-- Name: IX_Users_OrganizationId; Type: INDEX; Schema: public; Owner: -
--

CREATE INDEX "IX_Users_OrganizationId" ON public."Users" USING btree ("OrganizationId");


--
-- Name: IX_Users_OrganizationId_Email; Type: INDEX; Schema: public; Owner: -
--

CREATE UNIQUE INDEX "IX_Users_OrganizationId_Email" ON public."Users" USING btree ("OrganizationId", "Email");


--
-- Name: account account_userId_fkey; Type: FK CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.account
    ADD CONSTRAINT "account_userId_fkey" FOREIGN KEY ("userId") REFERENCES neon_auth."user"(id) ON DELETE CASCADE;


--
-- Name: invitation invitation_inviterId_fkey; Type: FK CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.invitation
    ADD CONSTRAINT "invitation_inviterId_fkey" FOREIGN KEY ("inviterId") REFERENCES neon_auth."user"(id) ON DELETE CASCADE;


--
-- Name: invitation invitation_organizationId_fkey; Type: FK CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.invitation
    ADD CONSTRAINT "invitation_organizationId_fkey" FOREIGN KEY ("organizationId") REFERENCES neon_auth.organization(id) ON DELETE CASCADE;


--
-- Name: member member_organizationId_fkey; Type: FK CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.member
    ADD CONSTRAINT "member_organizationId_fkey" FOREIGN KEY ("organizationId") REFERENCES neon_auth.organization(id) ON DELETE CASCADE;


--
-- Name: member member_userId_fkey; Type: FK CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.member
    ADD CONSTRAINT "member_userId_fkey" FOREIGN KEY ("userId") REFERENCES neon_auth."user"(id) ON DELETE CASCADE;


--
-- Name: session session_userId_fkey; Type: FK CONSTRAINT; Schema: neon_auth; Owner: -
--

ALTER TABLE ONLY neon_auth.session
    ADD CONSTRAINT "session_userId_fkey" FOREIGN KEY ("userId") REFERENCES neon_auth."user"(id) ON DELETE CASCADE;


--
-- Name: BillItems FK_BillItems_Bills_BillId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."BillItems"
    ADD CONSTRAINT "FK_BillItems_Bills_BillId" FOREIGN KEY ("BillId") REFERENCES public."Bills"("Id") ON DELETE CASCADE;


--
-- Name: Branches FK_Branches_Organizations_OrganizationId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Branches"
    ADD CONSTRAINT "FK_Branches_Organizations_OrganizationId" FOREIGN KEY ("OrganizationId") REFERENCES public."Organizations"("Id") ON DELETE CASCADE;


--
-- Name: InvoiceTemplateAssignments FK_InvoiceTemplateAssignments_InvoiceTemplates_InvoiceTemplate~; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."InvoiceTemplateAssignments"
    ADD CONSTRAINT "FK_InvoiceTemplateAssignments_InvoiceTemplates_InvoiceTemplate~" FOREIGN KEY ("InvoiceTemplateId") REFERENCES public."InvoiceTemplates"("Id") ON DELETE CASCADE;


--
-- Name: KitchenStations FK_KitchenStations_Printers_DefaultPrinterId1; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KitchenStations"
    ADD CONSTRAINT "FK_KitchenStations_Printers_DefaultPrinterId1" FOREIGN KEY ("DefaultPrinterId1") REFERENCES public."Printers"("Id");


--
-- Name: KotTicketItems FK_KotTicketItems_KotTickets_KotTicketId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."KotTicketItems"
    ADD CONSTRAINT "FK_KotTicketItems_KotTickets_KotTicketId" FOREIGN KEY ("KotTicketId") REFERENCES public."KotTickets"("Id") ON DELETE CASCADE;


--
-- Name: OrderItems FK_OrderItems_Orders_OrderId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."OrderItems"
    ADD CONSTRAINT "FK_OrderItems_Orders_OrderId" FOREIGN KEY ("OrderId") REFERENCES public."Orders"("Id") ON DELETE CASCADE;


--
-- Name: Orders FK_Orders_DiningTables_DiningTableId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Orders"
    ADD CONSTRAINT "FK_Orders_DiningTables_DiningTableId" FOREIGN KEY ("DiningTableId") REFERENCES public."DiningTables"("Id");


--
-- Name: Payments FK_Payments_Bills_BillId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Payments"
    ADD CONSTRAINT "FK_Payments_Bills_BillId" FOREIGN KEY ("BillId") REFERENCES public."Bills"("Id") ON DELETE CASCADE;


--
-- Name: PrintJobs FK_PrintJobs_Printers_PrinterId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."PrintJobs"
    ADD CONSTRAINT "FK_PrintJobs_Printers_PrinterId" FOREIGN KEY ("PrinterId") REFERENCES public."Printers"("Id") ON DELETE CASCADE;


--
-- Name: ProductVariants FK_ProductVariants_Products_ProductId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."ProductVariants"
    ADD CONSTRAINT "FK_ProductVariants_Products_ProductId" FOREIGN KEY ("ProductId") REFERENCES public."Products"("Id") ON DELETE CASCADE;


--
-- Name: Products FK_Products_Categories_CategoryId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Products"
    ADD CONSTRAINT "FK_Products_Categories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES public."Categories"("Id") ON DELETE CASCADE;


--
-- Name: Products FK_Products_TaxClassifications_TaxClassificationId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Products"
    ADD CONSTRAINT "FK_Products_TaxClassifications_TaxClassificationId" FOREIGN KEY ("TaxClassificationId") REFERENCES public."TaxClassifications"("Id");


--
-- Name: RefreshTokens FK_RefreshTokens_Users_UserId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."RefreshTokens"
    ADD CONSTRAINT "FK_RefreshTokens_Users_UserId" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: RolePermissions FK_RolePermissions_Permissions_PermissionId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."RolePermissions"
    ADD CONSTRAINT "FK_RolePermissions_Permissions_PermissionId" FOREIGN KEY ("PermissionId") REFERENCES public."Permissions"("Id") ON DELETE CASCADE;


--
-- Name: RolePermissions FK_RolePermissions_Roles_RoleId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."RolePermissions"
    ADD CONSTRAINT "FK_RolePermissions_Roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES public."Roles"("Id") ON DELETE CASCADE;


--
-- Name: Terminal FK_Terminal_Devices_DeviceId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Terminal"
    ADD CONSTRAINT "FK_Terminal_Devices_DeviceId" FOREIGN KEY ("DeviceId") REFERENCES public."Devices"("Id");


--
-- Name: Terminals FK_Terminals_Devices_DeviceId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Terminals"
    ADD CONSTRAINT "FK_Terminals_Devices_DeviceId" FOREIGN KEY ("DeviceId") REFERENCES public."Devices"("Id");


--
-- Name: UserRoles FK_UserRoles_Roles_RoleId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserRoles"
    ADD CONSTRAINT "FK_UserRoles_Roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES public."Roles"("Id") ON DELETE CASCADE;


--
-- Name: UserRoles FK_UserRoles_Users_UserId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."UserRoles"
    ADD CONSTRAINT "FK_UserRoles_Users_UserId" FOREIGN KEY ("UserId") REFERENCES public."Users"("Id") ON DELETE CASCADE;


--
-- Name: Users FK_Users_Branches_BranchId; Type: FK CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Users"
    ADD CONSTRAINT "FK_Users_Branches_BranchId" FOREIGN KEY ("BranchId") REFERENCES public."Branches"("Id") ON DELETE SET NULL;


--
-- PostgreSQL database dump complete
--

\unrestrict ALndqDuXbWog1FnrRJCHldwisfWqbGa4Evxb5eC1QxA24Ro180Jecw29LpijpbV

