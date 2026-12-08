Update "MST_CONTAINER" set
"PTI"='1'
where "SHIPPING_CD" = 'YML'
and "CONTAINER_TYPE" IN ('RF','RH','RQ');

update "MST_PORTSCHEDULE" set
"REMARKS" = ''
where "REMARKS" IS NOT NULL;

update public."MSM_VESSELS" set "SHIPPING_CD" = 'SEA' where "SHIPPING_CD" = 'CSS';
update public."MST_PORTSCHEDULE" set "SHIPPING_CD" = 'SEA' where "SHIPPING_CD" = 'CSS';
update public."MST_BL" set "SHIPPING_CD" = 'SEA' where "SHIPPING_CD" = 'CSS';
update public."MST_BOOKING" set "SHIPPING_CD" = 'SEA' where "SHIPPING_CD" = 'CSS';
update public."MST_CONTAINER" set "SHIPPING_CD" = 'SEA' where "SHIPPING_CD" = 'CSS';

insert into
	public."MstBlMstContainer"
select
	"MST_BL"."BL_ID"
	, "MST_CONTAINER"."CONTAINER_INFO_ID"
from
	public."MST_BL"
	join public."MST_CONTAINER"
		on "MST_BL"."BL_ID" = "MST_CONTAINER"."BL_ID";

update 
public."MST_CONTAINER" set
"INVENTORY_STATUS" = 'VPST'
where
"INVENTORY_STATUS" in ('VPGI','VPDS')
and "CONTAINER_INFO_ID" in
(
select "CONTAINER_INFO_ID"
from "YOT_YARD"
);

