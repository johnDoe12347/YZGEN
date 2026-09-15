@extends('layouts.app')
@php
    $currentRoute = Route::currentRouteName();
    $menu = \App\Models\Menu::where('route_url', $currentRoute)->first();
    $permission = null;
    if ($menu) {
        $permission = $menu->permissions
            ->where('role_name', Auth::user()->role)
            ->first();
    }
    $accessLevel = $permission->access_level ?? null;
@endphp
@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
                <div class="row mt-3">
                    @foreach (['success', 'error'] as $msg)
                            @if(session($msg))
                                <div class="alert alert-{{ $msg == 'success' ? 'success' : 'danger' }} alert-dismissible fade show mx-2"
                                    role="alert">
                                    {{ session($msg) }}
                                    <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                                </div>
                            @endif
                        @endforeach
                    {{-- Main Content --}}
                    <div class="col">
                        <div class="d-flex justify-content-between align-item-center">
                        <p class="fw-bold" style="font-size: 20px;">
                            @lang('localizationkeys.SchoolInfo') (@lang('localizationkeys.Total') {{ \App\Helpers\NumberHelper::formatByLocale($schools->total())}} @lang('localizationkeys.TotalCamp'))
                        </p>
                        </div>
                        <div class="mb-2">
                            {{-- Filter Form --}}
                            <form action="{{ route('school-infos.index') }}" method="GET"
                                class="row g-2 align-items-center mb-2" id="organizationForm">
                                @if(Auth::user()->role != 'TownshipUserRole')
                                <div class="col-12 col-md-2">
                                    <select class="form-select " name="school_organization" style="font-size:12px"
                                        id="schoolOrgFilter">
                                        <option value="">@lang('localizationkeys.AllOrganizations')</option>
                                        <option value="ဦးစီးဌာန" {{ request('school_organization') == 'ဦးစီးဌာန' ? 'selected' : '' }}>
                                            ဦးစီးဌာန</option>
                                        <option value="တိုင်းဒေသကြီးအစိုးရ" {{ request('school_organization') == 'တိုင်းဒေသကြီးအစိုးရ' ? 'selected' : '' }}>
                                            တိုင်းဒေသကြီးအစိုးရ</option>
                                        <option value="ကိုယ်ထူကိုယ်ထ" {{ request('school_organization') == 'ကိုယ်ထူကိုယ်ထ' ? 'selected' : '' }}>ကိုယ်ထူကိုယ်ထ</option>
                                    </select>
                                </div>
                                <div class="col-12 col-md-2">
                                    <select class="form-select" name="region" style="font-size:12px" id="regionFilter"
                                        onchange="this.form.submit()">
                                        <option value="">@lang('localizationkeys.AllRegionStates')</option>
                                        @foreach($regions as $region)
                                            <option value="{{ $region->id }}" {{ request('region') == $region->id ? 'selected' : '' }}>
                                                {{ $region->region_state_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>
                                @endif
                                <div class="col-12 col-md-2 position-relative">
                                    <input type="text" name="search" id="organizationSearchInput"
                                        value="{{ request('search') }}" class="my-form-control ps-2"
                                        placeholder="@lang('localizationkeys.SearchByCampName')">
                                    <i class="fa-solid fa-magnifying-glass"
                                        style="position:absolute; right:10px; top:50%; transform:translateY(-50%); color:#6c757d;"></i>
                                </div>
                                <div class=" col-12 col-lg-4 col-md-6 mt-2">
                                <!-- Print -->
                                <a href="{{ route('school-infos.print', request()->query()) }}" target="_blank" class="btn btn-sm btn-primary normal-btn">
                                    @lang('localizationkeys.Print')
                                </a>
                                <a href="{{ route('school-infos.campExport', request()->all()) }}" target="_blank" class="btn btn-sm btn-primary normal-btn">
                                     @lang('localizationkeys.ExportExcel')
                                </a>
                                @canWrite
                                    <a href="{{ route('school-infos.create') }}" class="btn btn-sm btn-primary " style="width: 110px">
                                    @lang('localizationkeys.AddNew')
                                    </a>
                                @endcanWrite
                                </div>
                                <!-- Delete -->
                                    <div class="col d-flex justify-content-end align-items-center gap-2">
                                        {{-- </div> --}}
                                    @if(Auth::user()->role != 'TownshipUserRole')
                                        {{-- <div class="col"> --}}
                                            <button type="button" class="btn btn-sm btn-danger all-delete-btn action-btn"
                                                hidden>
                                                @lang('localizationkeys.Delete')
                                            </button>
                                            <button type="button" class="btn btn-sm btn-warning inactive-btn action-btn" hidden>
                                                @lang('localizationkeys.Inactive')
                                            </button>
                                            {{--
                                        </div> --}}
                                    @endif
                                </div>
                            </form>
                        </div>
                        <div class="card">
                            <div class="card-body table-responsive">
                                <form action="{{ route('school-infos.destroyAll') }}" method="POST" id="bulkDeleteForm">
                                @csrf
                                @method('DELETE')
                                <input type="hidden" name="reason" id="inactiveReason">
                                <input type="hidden" name="inactive_date" id="inactiveDate">
                                <table class="table table-bordered">
                                    <thead style="font-size:14px; background-color: #dbeafe;">
                                        <tr style="text-align: center">
                                            @if(Auth::user()->role != 'TownshipUserRole')
                                            @canWrite
                                             <th class="text-center">
                                                <input type="checkbox" id="selectAllCheckBox">
                                            </th>
                                            @endcanWrite
                                            @endif
                                            <th>@lang('localizationkeys.No')</th>
                                            <th>@lang('localizationkeys.CampName')</th>
                                            <th>@lang('localizationkeys.DepartmentAndOrganization')</th>
                                            <th>@lang('localizationkeys.RegionStates')</th>
                                            <th>@lang('localizationkeys.Distinct')</th>
                                            <th>@lang('localizationkeys.Township')</th>
                                            {{-- <th>@lang('localizationkeys.PhoneNumber')</th> --}}
                                            <th>@lang('localizationkeys.Actions')</th>
                                        </tr>
                                    </thead>

                                    <tbody style="font-size:12px;background:transparent">
                                        @forelse($schools as $index => $school)
                                            <tr>
                                                @if(Auth::user()->role != 'TownshipUserRole')
                                                @canWrite
                                                <td class="text-center">
                                                    <input type="checkbox" class="row-checkbox" value="{{ $school->id }}">
                                                </td>
                                                @endcanWrite
                                                @endif
                                                <td style="text-align: right">
                                                    {{ \App\Helpers\NumberHelper::formatByLocale($schools->firstItem() + $index) }}
                                                </td>
                                                <td style="text-align: left">{{ $school->school_name }}</td>
                                                <td style="text-align: left">{{ $school->school_organization }}</td>
                                                <td style="text-align: left">
                                                    {{ $school->regionState->region_state_name ?? '-' }}
                                                </td>
                                                <td style="text-align: left">{{ $school->distinct->distinct_name ?? '-' }}</td>
                                                <td style="text-align: left">{{ $school->township->township_name ?? '-' }}</td>
                                                {{-- <td style="text-align: right">{{ $school->contact_phone_no }}</td> --}}
                                                <td>
                                                    @canWrite
                                                        <a href="{{ route('school-infos.edit', $school->id) }}"
                                                            class="btn btn-outline-primary btn-sm action-btn">
                                                            @lang('localizationkeys.Edit')
                                                        </a>
                                                        {{-- <form action="{{ route('school-infos.destroy', $school->id) }}"
                                                            method="POST" style="display: inline-block;"
                                                            onsubmit="return confirm('Are you sure to delete this school?');">
                                                            @csrf
                                                            @method('DELETE')
                                                            <button class="btn btn-outline-danger btn-sm action-btn">
                                                                @lang('localizationkeys.Delete')
                                                            </button>
                                                        </form> --}}
                                                    @endcanWrite
                                                </td>
                                            </tr>
                                        @empty
                                            <tr>
                                                <td colspan="8" class="text-center">
                                                    @lang('localizationkeys.NoDataFound')
                                                </td>
                                            </tr>
                                        @endforelse
                                    </tbody>
                                </table>
                                </form>
                                {{-- Pagination --}}
                            </div>
                            <div
                                class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center ">
                                {{-- <p class="fw-bold"> @lang('localizationkeys.Total'):
                                    {{ \App\Helpers\NumberHelper::formatByLocale($schools->total())}}
                                    @lang('localizationkeys.TotalCamp')
                                </p> --}}
                                {{ $schools->appends(request()->query())->links() }}
                            </div>
                        </div>
                        </div>
                        </div>
                    </div>
                </div>
            </div>
            {{-- Delete Confirmation Modal --}}
    <div class="modal fade" id="deleteConfirmModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">@lang('localizationkeys.Confirmation')</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    @lang('localizationkeys.ConfirmDelete')
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                        @lang('localizationkeys.ConfirmNo')
                    </button>
                    <button type="button" class="btn btn-danger" id="confirmDeleteBtn">
                        @lang('localizationkeys.ConfirmYes')
                    </button>
                </div>
            </div>
        </div>
    </div>
    {{-- Inactivate Confirmation Modal --}}
    <div class="modal fade" id="inactiveStudentModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <form method="POST" action="{{ route('school-infos.inactive') }}" id="inactiveStudentForm">
                    @csrf
                    <div class="modal-header">
                        <h5 class="modal-title">
                            @lang('localizationkeys.InactivateCamp')
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <div class="mb-3">
                            <label class="form-label">@lang('localizationkeys.Reason')</label>
                            <textarea name="reason" class="my-form-control" rows="3" required></textarea>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">@lang('localizationkeys.CampInactiveDate')</label>
                            <input type="text" name="inactive_date" id="inactive_date" autocomplete="off"
                                class="my-form-control" value="{{ now()->format('d/m/Y') }}">
                            <!-- Match Flatpickr format -->
                        </div>
                        <input type="hidden" name="is_inactive" value="1">
                        <input type="hidden" name="ids" id="inactiveStudentIds">
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                            @lang('localizationkeys.Cancel')
                        </button>
                        <button type="submit" class="btn btn-danger">
                            @lang('localizationkeys.Confirms')
                        </button>
                    </div>
                </form>
            </div>
        </div>
    </div>
            <script>
                document.addEventListener('DOMContentLoaded', function () {
                    let form = document.getElementById('organizationForm');
                    let orgFilter = document.getElementById('schoolOrgFilter');
                    let regionFilter = document.getElementById('regionFilter');
                    let searchInput = document.getElementById('organizationSearchInput');

                    orgFilter.addEventListener('change', function () {
                        form.submit();
                    });

                    regionFilter.addEventListener('change', function () {
                        form.submit();
                    });

                    searchInput.addEventListener('keydown', function (e) {
                        if (e.key === 'Enter') {
                            e.preventDefault();
                            form.submit();
                        }
                    });
                });
            </script>
       <script>
document.addEventListener('DOMContentLoaded', function () {

    const selectAll = document.getElementById('selectAllCheckBox');
    const checkboxes = document.querySelectorAll('.row-checkbox');
    const deleteButton = document.querySelector('.all-delete-btn');
    const inactiveButton = document.querySelector('.inactive-btn');

    const bulkForm = document.getElementById('bulkDeleteForm');
    const inactiveModal = new bootstrap.Modal(document.getElementById('inactiveStudentModal'));
    const inactiveForm = document.getElementById('inactiveStudentForm');
    const inactiveIdsInput = document.getElementById('inactiveStudentIds');

    // -------------------
    // Show/Hide Buttons
    // -------------------
    function updateButtons() {
        const anyChecked = [...checkboxes].some(cb => cb.checked);
        deleteButton.hidden = !anyChecked;
        inactiveButton.hidden = !anyChecked;
    }

    // -------------------
    // Select All
    // -------------------
    selectAll.addEventListener('click', () => {
        const allChecked = [...checkboxes].every(cb => cb.checked);
        checkboxes.forEach(cb => cb.checked = !allChecked);
        selectAll.checked = !allChecked;
        updateButtons();
    });

    checkboxes.forEach(cb => cb.addEventListener('click', updateButtons));

    // -------------------
    // BULK INACTIVE
    // -------------------
    inactiveButton.addEventListener('click', () => {
        const ids = [...document.querySelectorAll('.row-checkbox:checked')].map(cb => cb.value);
        if (!ids.length) return;

        inactiveIdsInput.value = ids.join(',');
        inactiveModal.show();
    });

    inactiveForm.addEventListener('submit', function (e) {
        e.preventDefault();

        const reason = this.querySelector('[name="reason"]').value;
        const date = this.querySelector('[name="inactive_date"]').value;
        const ids = inactiveIdsInput.value;

        function setHidden(name, value) {
            let input = bulkForm.querySelector(`[name="${name}"]`);
            if (!input) {
                input = document.createElement('input');
                input.type = 'hidden';
                input.name = name;
                bulkForm.appendChild(input);
            }
            input.value = value;
        }

        setHidden('ids', ids);
        setHidden('reason', reason);
        setHidden('inactive_date', date);

        bulkForm.action = "{{ route('school-infos.inactive') }}";

        // remove DELETE method if exists
        let methodInput = bulkForm.querySelector('input[name="_method"]');
        if (methodInput) methodInput.remove();

        bulkForm.submit();
    });

    // -------------------
    // BULK DELETE
    // -------------------
    let deleteForm = null;

    document.querySelectorAll('.all-delete-btn').forEach(btn => {
        btn.addEventListener('click', function () {
            deleteForm = bulkForm;
            new bootstrap.Modal(document.getElementById('deleteConfirmModal')).show();
        });
    });

    document.getElementById('confirmDeleteBtn').addEventListener('click', () => {
        if (!deleteForm) return;

        const ids = [...document.querySelectorAll('.row-checkbox:checked')].map(cb => cb.value);

        let input = bulkForm.querySelector('[name="ids"]');
        if (!input) {
            input = document.createElement('input');
            input.type = 'hidden';
            input.name = 'ids';
            bulkForm.appendChild(input);
        }

        input.value = ids.join(',');
        deleteForm.submit();
    });
    // Initialize Flatpickr
            flatpickr("#inactive_date", {
                dateFormat: "d/m/Y",
            });

});
</script>
@endsection