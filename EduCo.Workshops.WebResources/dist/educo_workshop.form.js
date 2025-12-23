var EduCo = EduCo || {};
EduCo.Workshop = EduCo.Workshop || {};

EduCo.Workshop.Form = (function () {
    "use strict";

    const PARTICIPANTS_SUBGRID = "subgrid_participants";
    const CURRENT_PARTICIPANTS_FIELD = "educo_currentparticipants";
    const WORKSHOP_DATE_FIELD = "educo_workshopdate";

    let refreshScheduled = false;

    /* =========================
       FORM EVENTS
    ========================= */

    function onLoad(executionContext) {
        const formContext = executionContext.getFormContext();

        const grid = formContext.getControl(PARTICIPANTS_SUBGRID);
        if (grid && typeof grid.addOnLoad === "function") {
            grid.addOnLoad(function () {
                scheduleRefreshField(formContext);
            });
        }

        const dateAttr = formContext.getAttribute(WORKSHOP_DATE_FIELD);
        if (dateAttr) {
            dateAttr.addOnChange(function () {
                validateWorkshopDate(formContext);
            });
        }

        formContext.data.entity.addOnSave(function (saveContext) {
            if (!validateWorkshopDate(formContext)) {
                saveContext.getEventArgs().preventDefault();
            }
        });

        scheduleRefreshField(formContext);
    }

    /* =========================
       PARTICIPANT COUNT REFRESH
    ========================= */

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

        Xrm.WebApi.retrieveRecord(
            "educo_workshop",
            cleanId,
            "?$select=" + CURRENT_PARTICIPANTS_FIELD
        )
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
                console.warn(
                    "Failed to retrieve current participants:",
                    err && err.message ? err.message : err
                );
            });
    }

    /* =========================
       DATE VALIDATION
    ========================= */

    function validateWorkshopDate(formContext) {
        const dateAttr = formContext.getAttribute(WORKSHOP_DATE_FIELD);
        const dateCtrl = formContext.getControl(WORKSHOP_DATE_FIELD);

        if (!dateAttr || !dateCtrl) return true;

        const value = dateAttr.getValue();

        if (!value) {
            dateCtrl.setNotification(
                "Workshop date is required and must be in the future.",
                "workshop_date_required"
            );
            return false;
        }

        const selectedDate = new Date(value);
        selectedDate.setHours(0, 0, 0, 0);

        const today = new Date();
        today.setHours(0, 0, 0, 0);

        if (selectedDate <= today) {
            dateCtrl.setNotification(
                "Workshop date must be set to a future date.",
                "workshop_date_future"
            );
            return false;
        }

        dateCtrl.clearNotification("workshop_date_required");
        dateCtrl.clearNotification("workshop_date_future");

        return true;
    }

    return {
        onLoad: onLoad
    };
})();
