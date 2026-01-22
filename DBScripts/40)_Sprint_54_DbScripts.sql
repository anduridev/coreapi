IF Not EXISTS(SELECT 1 FROM sys.columns WHERE Name in(N'Occupation') AND Object_ID = Object_ID(N'Common.JsonList'))
BEGIN
Insert Into Common.jsonlist(Id,ModuleName,ScreenName,Code,Name,JsonData,CreatedDate,Createdby,Status)
values
(NEWID(),'Occupation ','Occupation','Occupation','Occupation',
'{"Occupations":[{"Name":"Accountant","Code":"accountant","Recorder":1},{"Name":"Actor / Actress","Code":"actor_actress","Recorder":2},
{"Name":"Architect","Code":"architect","Recorder":3},{"Name":"Artist","Code":"artist","Recorder":4},
{"Name":"Assistant","Code":"assistant","Recorder":5},{"Name":"Auditor","Code":"auditor","Recorder":6},
{"Name":"Broker","Code":"broker","Recorder":7},{"Name":"Business","Code":"business","Recorder":8},
{"Name":"Chartered Accountant","Code":"chartered_accountant","Recorder":9},{"Name":"Chef","Code":"chef","Recorder":10},
{"Name":"Consultant","Code":"consultant","Recorder":11},{"Name":"Customer Service Executive","Code":"customer_service_executive","Recorder":12},
{"Name":"Dentist","Code":"dentist","Recorder":13},{"Name":"Designer","Code":"designer","Recorder":14},
{"Name":"Doctor","Code":"doctor","Recorder":15},{"Name":"Driver","Code":"driver","Recorder":16},
{"Name":"Engineer","Code":"engineer","Recorder":17},{"Name":"Factory Worker","Code":"factory_worker","Recorder":18},
{"Name":"Gardener","Code":"gardener","Recorder":19},{"Name":"Government Worker","Code":"government_worker","Recorder":20},
{"Name":"Housekeeping","Code":"housekeeping","Recorder":21},{"Name":"Journalist","Code":"journalist","Recorder":22},
{"Name":"Judge","Code":"judge","Recorder":23},{"Name":"Labourer","Code":"labourer","Recorder":24},{"Name":"Lawyer","Code":"lawyer","Recorder":25},
{"Name":"Librarian","Code":"librarian","Recorder":26},{"Name":"Manager","Code":"manager","Recorder":27},
{"Name":"Mechanic","Code":"mechanic","Recorder":28},{"Name":"Musician","Code":"musician","Recorder":29},
{"Name":"Nurses","Code":"nurses","Recorder":30},{"Name":"Officer","Code":"officer","Recorder":31},
{"Name":"Pharmacist","Code":"pharmacist","Recorder":32},{"Name":"Physician","Code":"physician","Recorder":33},{"Name":"Pilot","Code":"pilot","Recorder":34},{"Name":"Plumber","Code":"plumber","Recorder":35},{"Name":"Police Officer","Code":"police_officer","Recorder":36},{"Name":"Real Estate Agent","Code":"real_estate_agent","Recorder":37},{"Name":"Receptionist","Code":"receptionist","Recorder":38},{"Name":"Researcher","Code":"researcher","Recorder":39},{"Name":"Retired","Code":"retired","Recorder":40},{"Name":"Salesman","Code":"salesman","Recorder":41},{"Name":"Self Employed","Code":"self_employed","Recorder":42},{"Name":"Scientist","Code":"scientist","Recorder":43},{"Name":"Secretary","Code":"secretary","Recorder":44},{"Name":"Security Officer","Code":"security_officer","Recorder":45},{"Name":"Social Workers","Code":"social_workers","Recorder":46},{"Name":"Software Developer","Code":"software_developer","Recorder":47},{"Name":"Supervisor","Code":"supervisor","Recorder":48},{"Name":"Surveyor","Code":"surveyor","Recorder":49},{"Name":"Teacher","Code":"teacher","Recorder":50},{"Name":"Technician","Code":"technician","Recorder":51},
{"Name":"Travel Agent","Code":"travel_agent","Recorder":52}]}',GETUTCDATE(),'System',1)
end
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_SCHEMA = 'Kyc' AND TABLE_NAME = 'UserProfile' AND COLUMN_NAME = 'Occupation')
BEGIN
    ALTER TABLE Kyc.UserProfile ADD  Occupation nvarchar(100) NULL;
END

update  Master.Products set KycRequirements='[{"AccountType":"Personal","requirements":"FullName,Basic,Address,Documents"},{"AccountType":"Business","requirements":"FullName,Basic,Address,UBO,Documents"}]' where supportedactions like '%payoutcrypto%'



select  * from master.productpairs  where ProductId   in (select id from master.products   where supportedactions like '%payoutfiat%' ) 
and  PairName not in ('idr/idr')
 

 IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_SCHEMA = 'Master' AND TABLE_NAME = 'ProductPairs' AND COLUMN_NAME = 'TransactionAdditionalFields')
BEGIN
    ALTER TABLE Master.ProductPairs ADD  TransactionAdditionalFields nvarchar(MAX) NULL;
END
 
update  master.productpairs set  TransactionAdditionalFields='[{"label":"Purpose","key":"purpose","isMandatory":"true","fieldType":"dropdown","url":"purpose"},{"label":"Source Of Funds","key":"SourceOfFunds","isMandatory":"true","fieldType":"dropdown","url":"sourceoffunds"}]'  where ProductId   in (select id from master.products   where supportedactions like '%payoutfiat%' ) 
and  PairName not in ('idr/idr')

IF EXISTS (
    SELECT 1 
    FROM kyc.CustomerIdTypes
    WHERE IdType IN (
        'DIRECTORS_REGISTRY',
        'SHAREHOLDER_REGISTRY',
        'INCUMBENCY_CERT',
        'INCORPORATION_ARTICLES',
        'STATE_REGISTRY',
        'PROOF_OF_ADDRESS'
    )
)
BEGIN
    UPDATE kyc.CustomerIdTypes
    SET IdType = CASE 
        WHEN IdType = 'DIRECTORS_REGISTRY' THEN 'Directors Registry'
        WHEN IdType = 'SHAREHOLDER_REGISTRY' THEN 'Shareholder Registry'
        WHEN IdType = 'INCUMBENCY_CERT' THEN 'Certificate of Incorporation'
        WHEN IdType = 'INCORPORATION_ARTICLES' THEN 'Incorporation Articles'
        WHEN IdType = 'STATE_REGISTRY' THEN 'State Registry'
        WHEN IdType = 'PROOF_OF_ADDRESS' THEN 'Proof Of Address'
        ELSE IdType
    END
    WHERE IdType IN (
        'DIRECTORS_REGISTRY',
        'SHAREHOLDER_REGISTRY',
        'INCUMBENCY_CERT',
        'INCORPORATION_ARTICLES',
        'STATE_REGISTRY',
        'PROOF_OF_ADDRESS'
    );
END
