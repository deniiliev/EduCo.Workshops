var EduCo = EduCo || {};
EduCo.Workshop = EduCo.Workshop || {};

EduCo.Workshop.Form = (function () {
    "use strict";

    const PARTICIPANTS_SUBGRID = "subgrid_participants";
    const CURRENT_PARTICIPANTS_FIELD = "educo_currentparticipants";

    let refreshScheduled = false;

    function onLoad(executionContext) {
        const formContext = executionContext.getFormContext();

        const grid = formContext.getControl(PARTICIPANTS_SUBGRID);
        if (grid && typeof grid.addOnLoad === "function") {
            grid.addOnLoad(function () {
                scheduleRefreshField(formContext);
            });
        }

        scheduleRefreshField(formContext);
    }

    function scheduleRefreshField(formContext) {
        if (refreshScheduled) return;
        refreshScheduled = true;

        setTimeout(function () {
            refreshScheduled = false;
            refreshCurrentParticipantsField(formContext);
        }, 300);
    }

    function refreshCurrentParticipantsField(formContext) {
        const id = formContext.data.entity.getId();
        if (!id) return;

        const cleanId = id.replace(/[{}]/g, "");

        Xrm.WebApi.retrieveRecord("educo_workshop", cleanId, "?$select=" + CURRENT_PARTICIPANTS_FIELD)
            .then(function (result) {
                const attr = formContext.getAttribute(CURRENT_PARTICIPANTS_FIELD);
                if (!attr) return;

                const latest = result[CURRENT_PARTICIPANTS_FIELD];
                if (attr.getValue() !== latest) {
                    attr.setValue(latest);
                    attr.setSubmitMode("never"); 
                }
            })
            .catch(function (err) {
                console.warn("Failed to retrieve current participants:", err && err.message ? err.message : err);
            });
    }

    return {
        onLoad: onLoad
    };
})();
