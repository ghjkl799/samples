/*
EXEC dbo.Refresh_Authz_Beo
SELECT * FROM dbo.Authz_Beo
*/

--SELECT * FROM Claims
--SELECT * FROM Rules

SELECT

l.UserId,
r.ResourceId,
r.Permission


FROM (

SELECT 
u.UserId,
l_rbeo = dbeo.RBeo 
FROM Users u
,	Claims c

JOIN dbo.Authz_Beo dbeo
ON c.Beo = dbeo.LBeo

WHERE c.UserId IS NULL
AND c.Szerv IS NULL

) l

JOIN (

SELECT
r_rbeo = dbeo.RBeo,
re.ResourceId,
ru.Permission
FROM Resources re
,Rules ru

JOIN dbo.Authz_Beo dbeo
ON ru.Beo = dbeo.LBeo

WHERE ru.ResourceId IS NULL
AND ru.Szerv IS NULL
AND dbeo.Tavolsag >= ru.MaxBeoTavolsag

) r

ON l.l_rbeo = r.r_rbeo



SELECT
*
--DISTINCT UserId, ResourceId

FROM (

SELECT

c.UserId,
dsz.RSzerv,
dbeo.RBeo

FROM dbo.Claims c

JOIN dbo.Authz_Szerv dsz
ON c.Szerv = dsz.LSzerv

JOIN dbo.Authz_Beo dbeo
ON c.Beo = dbeo.LBeo

WHERE c.UserId = 1

) u

JOIN (

SELECT

r.ResourceId,
dsz.RSzerv,
dbeo.RBeo

FROM dbo.Rules r

JOIN dbo.Authz_Szerv dsz
ON r.Szerv = dsz.LSzerv

JOIN dbo.Authz_Beo dbeo
ON r.Beo = dbeo.LBeo

WHERE 1=1
AND dsz.Tavolsag >= r.MaxSzervTavolsag
AND dbeo.Tavolsag >= r.MaxBeoTavolsag

) r

ON u.RBeo = r.RBeo
AND u.RSzerv = r.RSzerv