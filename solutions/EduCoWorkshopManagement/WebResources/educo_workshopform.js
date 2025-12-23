
var EduCo = EduCo || {};
EduCo.Workshop = EduCo.Workshop || {};

EduCo.Workshop = (function () {
    "use strict";

    const PARTICIPANTS_SUBGRID = "subgrid_participants"; 
    const CURRENT_PARTICIPANTS_FIELD = "educo_currentparticipants";

    function onLoad(executionContext) {
        const formContext = executionContext.getFormContext();

        const grid = formContext.getControl(PARTICIPANTS_SUBGRID);
        if (grid && typeof grid.addOnLoad === "function") {
            grid.addOnLoad(function () {
                refreshCurrentParticipants(formContext);
            });
        }

        refreshCurrentParticipants(formContext);
    }

    function refreshCurrentParticipants(formContext) {
        formContext.data.refresh(false).then(
            function () {
            },
            function (err) {
                console.warn("Failed to refresh Workshop form data:", err && err.message ? err.message : err);
            }
        );
    }

    return {
        onLoad: onLoad
    };
})();
