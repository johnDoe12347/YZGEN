@extends('layouts.app')

@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
            <div class="row pt-0 pt-lg-3">
                <div class="col">
                    @if (session('success'))
                        <div class="alert alert-success alert-dismissible fade show" role="alert">
                            {{ session('success') }}
                            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
                        </div>
                    @endif
                    <div class="d-flex justify-content-between align-items-center">
                        <p class="fw-bold" style="font-size: 20px;">@lang('localizationkeys.StudentList')
                            ( @lang('localizationkeys.Total')
                            {{ \App\Helpers\NumberHelper::formatByLocale($students->total())}}
                            @lang('localizationkeys.StudentTotal'))
                        </p>
                    </div>
                    <div class="row align-items-center mb-2">
                        <!-- FILTER AREA (UNCHANGED LOGIC) -->
                        <form action="{{ route('student.list') }}" method="GET" id="studentFilterForm">
                            <div class="row g-2 align-items-center mb-2">
                                <!-- Organization -->
                                <div class="col-6 col-md-2">
                                    <select class="form-select my-form-control" name="school_organization"
                                        style="font-size:12px" id="schoolOrgFilter">
                                        <option value="">@lang('localizationkeys.AllOrganizations')</option>
                                        <option value="ဦးစီးဌာန" {{ request('school_organization') == 'ဦးစီးဌာန' ? 'selected' : '' }}>
                                            ဦးစီးဌာန
                                        </option>
                                        <option value="တိုင်းဒေသကြီးအစိုးရ" {{ request('school_organization') == 'တိုင်းဒေသကြီးအစိုးရ' ? 'selected' : '' }}>
                                            တိုင်းဒေသကြီးအစိုးရ
                                        </option>
                                        <option value="ကိုယ်ထူကိုယ်ထ" {{ request('school_organization') == 'ကိုယ်ထူကိုယ်ထ' ? 'selected' : '' }}>
                                            ကိုယ်ထူကိုယ်ထ
                                        </option>
                                    </select>
                                </div>
                                <!-- Gender -->
                                <div class="col-6 col-md-2">
                                    <select class="form-select my-form-control" name="gender" style="font-size:12px"
                                        id="genderFilter">
                                        <option value="">@lang('localizationkeys.AllStudents')</option>
                                        <option value="ကျား" {{ request('gender') == 'ကျား' ? 'selected' : '' }}>ကျား
                                        </option>
                                        <option value="မ" {{ request('gender') == 'မ' ? 'selected' : '' }}>မ</option>
                                        <option value="ကိုရင်" {{ request('gender') == 'ကိုရင်' ? 'selected' : '' }}>
                                            ကိုရင်</option>
                                        <option value="သီလရှင်" {{ request('gender') == 'သီလရှင်' ? 'selected' : '' }}>
                                            သီလရှင်</option>
                                    </select>
                                </div>
                                {{-- level --}}
                                <div class="col-6 col-md-2">
                                    <select class="form-select my-form-control" name="level" style="font-size:12px"
                                        id="levelFilter">
                                        <option value="">@lang('localizationkeys.AllLevels')</option>
                                        @foreach($levels as $level)
                                            <option value="{{ $level }}" {{ request('level') == $level ? 'selected' : '' }}>
                                                {{ $level }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>
                                @if(Auth::user()->role === 'TownshipUserRole')
                                    <!-- Search -->
                                    <div class="col-12 col-md-2 position-relative">
                                        <input type="text" name="search" id="studentSearchInput"
                                            value="{{ request('search') }}" class="my-form-control ps-2 w-100"
                                            placeholder="@lang('localizationkeys.SearchByStudentName')">
                                        <i class="fa-solid fa-magnifying-glass"
                                            style="position:absolute; right:10px; top:50%; transform:translateY(-50%); color:#6c757d;">
                                        </i>
                                    </div>
                                    <div class="col-12 col-lg-4">
                                        <a href="{{ route('student.print', request()->all()) }}" target="_blank"
                                            class="btn btn-sm btn-primary normal-btn">
                                            @lang('localizationkeys.Print')
                                        </a>
                                        <a href="{{ route('student.exportExcelFile', request()->all()) }}" target="_blank"
                                            class="btn btn-sm btn-primary normal-btn">
                                            @lang('localizationkeys.ExportExcel')
                                        </a>
                                        <a href="{{ route('student.create') }}" class="btn btn-sm btn-primary normal-btn">
                                            @lang('localizationkeys.AddNew')
                                        </a>
                                    </div>
                                @endif
                                @if(Auth::user()->role != 'TownshipUserRole')
                                {{-- Region --}}
                                <div class=" col-6 col-md-2">
                                    <select class="form-select my-form-control" name="region_state_id"
                                        style="font-size:12px" id="regionStateFilter">
                                        <option value="">@lang('localizationkeys.AllRegionStates')</option>
                                        @foreach($regionsStates as $region)
                                            <option value="{{ $region->id }}" {{ request('region_state_id') == $region->id ? 'selected' : '' }}>
                                                {{ $region->region_state_name }}
                                            </option>
                                        @endforeach
                                    </select>
                                </div>
                                {{-- Distinct --}}
                                <div class="col-6 col-md-2">
                                    <select class="form-select" id="distinctSelect" name="distinct_id"
                                        data-old="{{ old('distinct_id') }}" data-selected="{{ request('distinct_id') }}"
                                        style="font-size:12px">
                                        <option value="" disabled selected>
                                            @lang('localizationkeys.AllDistincts')
                                        </option>
                                    </select>
                                </div>
                                {{-- Township --}}
                                <div class="col-6 col-md-2">
                                    <select class="form-select" id="townshipSelect" name="township_id"
                                        data-old="{{ old('township_id') }}" style="font-size:12px"
                                        data-selected="{{ request('township_id') }}">
                                        <option value="" disabled selected>
                                            @lang('localizationkeys.AllTownships')
                                        </option>
                                    </select>
                                </div>

                                <!-- Search -->
                                <div class="col-12 col-md-2 position-relative">
                                    <input type="text" name="search" id="studentSearchInput"
                                        value="{{ request('search') }}" class="my-form-control ps-2 w-100"
                                        placeholder="@lang('localizationkeys.SearchByStudentName')">
                                    <i class="fa-solid fa-magnifying-glass"
                                        style="position:absolute; right:10px; top:50%; transform:translateY(-50%); color:#6c757d;">
                                    </i>
                                </div>
                                <div class="col-12 col-md-6">
                                    <a href="{{ route('student.print', request()->all()) }}" target="_blank"
                                        class="btn btn-sm btn-primary normal-btn">
                                        @lang('localizationkeys.Print')
                                    </a>
                                    <a href="{{ route('student.exportExcelFile', request()->all()) }}" target="_blank"
                                        class="btn btn-sm btn-primary normal-btn">
                                        @lang('localizationkeys.ExportExcel')
                                    </a>
                                    @canWrite
                                    <a href="{{ route('student.create') }}" class="btn btn-sm btn-primary"
                                        style="width: 110px">
                                        @lang('localizationkeys.AddNew')
                                    </a>
                                    @endcanWrite
                                </div>
                                @endif
                                <!-- Delete -->
                                <div class="col d-flex justify-content-end align-items-center gap-2">
                                    {{-- </div> --}}
                                @canWrite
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
                                @endcanWrite
                            </div>
                        </form>
                        {{--
                    </div> --}}

                    <div class="card">
                        <div class="card-body table-responsive">
                            <form action="{{ route('student.destroyAll') }}" method="POST" id="bulkDeleteForm">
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
                                            <th>@lang('localizationkeys.Name')</th>
                                            <th>@lang('localizationkeys.Level')</th>
                                            <th>@lang('localizationkeys.Gender')</th>
                                            <th>@lang('localizationkeys.DateofBirth')</th>
                                            <th>@lang('localizationkeys.Age')</th>
                                            <th>@lang('localizationkeys.FatherName')</th>
                                            <th>@lang('localizationkeys.MotherName')</th>
                                            <th>@lang('localizationkeys.CampName')</th>
                                            <th>@lang('localizationkeys.Township')</th>
                                            <th>@lang('localizationkeys.Organization')</th>
                                            <th>@lang('localizationkeys.LastAttendedSchoolName')</th>
                                            <th>@lang('localizationkeys.LastAttendedSchoolTownship')</th>
                                            <th>@lang('localizationkeys.LastAttendedSchoolGrade')</th>
                                            <th>@lang('localizationkeys.LastAttendedSchoolYear')</th>
                                            <th>@lang('localizationkeys.Remarks')</th>
                                            <th>@lang('localizationkeys.Actions')</th>
                                        </tr>
                                    </thead>
                                    <tbody style="font-size:12px;background:transparent">
                                        @forelse($students as $index => $student)
                                        <tr>
                                            @if(Auth::user()->role != 'TownshipUserRole')
                                            @canWrite
                                            <td class="text-center">
                                                <input type="checkbox" name="student_ids[]" value="{{ $student->id }}"
                                                    class="row-checkbox">
                                            </td>
                                            @endcanWrite
                                            @endif
                                            <td style="text-align: right">
                                                {{ \App\Helpers\NumberHelper::formatByLocale($students->firstItem() + $index) }}
                                            </td>
                                            <td style="text-align: left"><a
                                                    href="{{ route('student.profile', $student->id) }}">{{ $student->student_name }}</a>
                                            </td>
                                            <td style="text-align: left">{{ $student->level }}</td>
                                            <td style="text-align: left">{{ $student->gender }}</td>
                                            <td style="text-align: right">
                                                {{ \App\Helpers\NumberHelper::formatByLocale($student->dob->format('d-m-Y')) }}
                                            </td>
                                            <td style="text-align: right">
                                                @php
                                                    $dob = $student->dob;
                                                    $today = now();
                                                    $academic_period_end_year = $academic_period_end_date;//2025-03-31
                                                    $years = $academic_period_end_year->year - $dob->year;
                                                    $months = $today->month - $dob->month;
                                                    if ($months < 0) {
                                                        $years--;
                                                        $months += 12;
                                                    }
                                                    $yearPart = \App\Helpers\NumberHelper::formatByLocale($years);
                                                    $monthPart = \App\Helpers\NumberHelper::formatByLocale($months);
                                                @endphp
                                                {{ $yearPart }} @lang('localizationkeys.Year') {{ $monthPart }}
                                                @lang('localizationkeys.Month')
                                            </td>
                                            <td style="text-align: left">
                                                {{ $student->parentInfo->father_name ?? 'N/A' }}
                                            </td>
                                            <td style="text-align: left">
                                                {{ $student->parentInfo->mother_name ?? 'N/A' }}
                                            </td>
                                            <td style="text-align: left">
                                                {{ $student->schoolInfo->school_name ?? 'N/A' }}
                                            </td>
                                            <td style="text-align: left">
                                                {{ $student->township->township_name ?? 'N/A' }}
                                            </td>
                                            <td style="text-align: left">
                                                {{ $student->schoolInfo->school_organization ?? 'N/A' }}
                                            </td>
                                            <td style="text-align: left">{{ $student->last_attended_school_name }}</td>
                                            <td style="text-align: left">{{ $student->last_attended_school_township }}
                                            </td>
                                            <td style="text-align: left">{{ $student->last_attended_school_grade }}</td>
                                            <td style="text-align: left">{{ $student->last_attended_school_year }}</td>
                                            <td style="text-align: left">{{ $student->remark }}</td>
                                            {{-- <td>{{ $student->schoolInfo->regionState->region_state_name }}</td>
                                            --}}

                                            <td>
                                                <a href="{{ route('student.profile', $student->id) }}"
                                                    class="btn btn-sm btn-outline-success" style="width: 80px">
                                                    @lang('localizationkeys.Profile')
                                                </a>
                                                @canWrite
                                                @if(Auth::user()->role != 'TownshipUserRole')
                                                    <a href="{{ route('student.edit', $student->id) }}"
                                                        class="btn btn-sm btn-outline-primary" style="width: 80px">
                                                        @lang('localizationkeys.Edit')
                                                    </a>
                                                @endif
                                                @endcanWrite
                                            </td>
                                        </tr>
                                        @empty
                                        <tr>
                                            <td colspan="12" class="text-center">No students found</td>
                                        </tr>
                                        @endforelse
                                    </tbody>
                                </table>
                                {{-- Pagination --}}
                            </form>
                        </div>
                        <div
                            class="d-flex mx-3 flex-wrap justify-content-md-between justify-content-center align-items-center ">
                            {{-- <p class="fw-bold"> @lang('localizationkeys.Total')
                                {{ \App\Helpers\NumberHelper::formatByLocale($students->total())}}
                                @lang('localizationkeys.StudentTotal')
                            </p> --}}
                            {{-- {{ \App\Helpers\NumberHelper::ConvertNoEngToMm($students->links())}} --}}
                            {{ $students->links() }}
                        </div>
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
            <form method="POST" action="{{ route('student.inactive') }}" id="inactiveStudentForm">
                @csrf
                <div class="modal-header">
                    <h5 class="modal-title">
                        @lang('localizationkeys.InactivateStudent')
                    </h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <div class="mb-3">
                        <label class="form-label">@lang('localizationkeys.Reason')</label>
                        <textarea name="reason" class="my-form-control" rows="3" required></textarea>
                    </div>
                    <div class="mb-3">
                        <label class="form-label">@lang('localizationkeys.StudentInactiveDate')</label>
                        <input type="text" name="inactive_date" id="inactive_date" autocomplete="off"
                            class="my-form-control" value="{{ now()->format('d/m/Y') }}">
                        <!-- Match Flatpickr format -->
                    </div>
                    <input type="hidden" name="is_inactive" value="1">
                    <input type="hidden" name="student_ids" id="inactiveStudentIds">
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
        // Elements
        const form = document.getElementById('studentFilterForm');
        const searchInput = document.getElementById('studentSearchInput');
        const orgFilter = document.getElementById('schoolOrgFilter');
        const genderFilter = document.getElementById('genderFilter');
        const levelFilter = document.getElementById('levelFilter');
        const regionStateFilter = document.getElementById('regionStateFilter');
        const distinctFilter = document.getElementById('distinctSelect');
        const townshipFilter = document.getElementById('townshipSelect');

        const selectAllHeader = document.getElementById('selectAllCheckBox');
        const checkboxes = document.querySelectorAll('.row-checkbox');
        const deleteButton = document.querySelector('.all-delete-btn');
        const inactiveButton = document.querySelector('.inactive-btn');
        const inactiveModalEl = document.getElementById('inactiveStudentModal');
        const inactiveModal = new bootstrap.Modal(inactiveModalEl);
        const inactiveForm = document.getElementById('inactiveStudentForm');
        const bulkForm = document.getElementById('bulkDeleteForm');
        const inactiveStudentIdsInput = document.getElementById('inactiveStudentIds');

        const defaultSelectText = "{{ __('localizationkeys.Select') }}";

        // ---------------------------
        // Utility functions
        // ---------------------------
        const resetSelect = (select, text = defaultSelectText) => {
            select.innerHTML = `<option value="" disabled selected>${text}</option>`;
        };

        const updateDeleteButtonState = () => {
            const anyChecked = [...checkboxes].some(cb => cb.checked);
            deleteButton.hidden = !anyChecked;
            inactiveButton.hidden = !anyChecked;
        };

        const fetchDistincts = (regionId) => {
            resetSelect(distinctFilter, 'Loading...');
            resetSelect(townshipFilter);
            if (!regionId) {
                // if "All" selected, show default text only
                resetSelect(distinctFilter, defaultSelectText);
                resetSelect(townshipFilter, defaultSelectText);
                return;
            }
            fetch(`/distincts-by-state?state_id=${regionId}`)
                .then(res => res.json())
                .then(distincts => {
                    resetSelect(distinctFilter);
                    distincts.forEach(d => {
                        distinctFilter.insertAdjacentHTML(
                            'beforeend',
                            `<option value="${d.id}">${d.distinct_name}</option>`
                        );
                    });
                    // If a previously selected distinct exists, restore it
                    if (distinctFilter.dataset.selected) {
                        distinctFilter.value = distinctFilter.dataset.selected;
                        fetchTownships(distinctFilter.value);
                    }
                });
        };

        const fetchTownships = (distinctId) => {
            resetSelect(townshipFilter, 'Loading...');
            if (!distinctId) {
                resetSelect(townshipFilter, defaultSelectText);
                return;
            }
            fetch(`/townships-by-distinct?distinct_id=${distinctId}`)
                .then(res => res.json())
                .then(townships => {
                    resetSelect(townshipFilter);
                    townships.forEach(t => {
                        townshipFilter.insertAdjacentHTML(
                            'beforeend',
                            `<option value="${t.id}">${t.township_name}</option>`
                        );
                    });
                    if (townshipFilter.dataset.selected) {
                        townshipFilter.value = townshipFilter.dataset.selected;
                    }
                });
        };


        // ---------------------------
        // Filters auto-submit
        // ---------------------------
        // Event listeners
        regionStateFilter.addEventListener('change', () => {
            const regionId = regionStateFilter.value;
            fetchDistincts(regionId);
            form.submit();
        });

        distinctFilter.addEventListener('change', () => {
            fetchTownships(distinctFilter.value);
            form.submit();
        });

        townshipFilter.addEventListener('change', () => {
            form.submit();
        });

        // On page load, restore previous selection
        if (regionStateFilter.value) {
            fetchDistincts(regionStateFilter.value);
        }

        searchInput.addEventListener('keydown', e => {
            if (e.key === 'Enter') {
                e.preventDefault();
                form.submit();
            }
        });

        [orgFilter, genderFilter, levelFilter].forEach(el => {
            el.addEventListener('change', () => form.submit());
        });
        // Restore focus after reload
        if (searchInput.value) {
            searchInput.focus();
            const val = searchInput.value;
            searchInput.value = '';
            searchInput.value = val;
        }
        if (regionStateFilter.value) fetchDistincts(regionStateFilter.value);
        regionStateFilter.addEventListener('change', () => fetchDistincts(regionStateFilter.value));
        distinctFilter.addEventListener('change', () => fetchTownships(distinctFilter.value));

        // ---------------------------
        // Select all / checkboxes
        // ---------------------------
        selectAllHeader.addEventListener('click', () => {
            const allChecked = [...checkboxes].every(cb => cb.checked);
            checkboxes.forEach(cb => cb.checked = !allChecked);
            selectAllHeader.checked = !allChecked;
            updateDeleteButtonState();
        });
        checkboxes.forEach(cb => cb.addEventListener('click', updateDeleteButtonState));

        // ---------------------------
        // Inactive modal logic
        // ---------------------------
        inactiveButton.addEventListener('click', () => {
            const checkedIds = [...document.querySelectorAll('.row-checkbox:checked')].map(cb => cb.value);
            if (!checkedIds.length) return;
            inactiveStudentIdsInput.value = checkedIds.join(',');
            inactiveModal.show();
        });

        inactiveForm.addEventListener('submit', e => {
            e.preventDefault();

            // Add hidden inputs to bulk form
            const reason = inactiveForm.querySelector('textarea[name="reason"]').value;
            const inactive_date = inactiveForm.querySelector('input[name="inactive_date"]').value;
            const student_ids = inactiveStudentIdsInput.value;

            const addOrUpdateHidden = (name, value) => {
                let input = bulkForm.querySelector(`input[name="${name}"]`);
                if (!input) {
                    input = document.createElement('input');
                    input.type = 'hidden';
                    input.name = name;
                    bulkForm.appendChild(input);
                }
                input.value = value;
            };

            addOrUpdateHidden('reason', reason);
            addOrUpdateHidden('inactive_date', inactive_date);
            addOrUpdateHidden('student_ids', student_ids);

            bulkForm.action = "{{ route('student.inactive') }}";
            const methodInput = bulkForm.querySelector('input[name="_method"]');
            if (methodInput) methodInput.remove();

            bulkForm.submit();
        });

        // ---------------------------
        // Delete button logic
        // ---------------------------
        let deleteForm = null;
        document.querySelectorAll('.delete-btn, .all-delete-btn').forEach(btn => {
            btn.addEventListener('click', function () {
                deleteForm = this.classList.contains('all-delete-btn') ? bulkForm : this.closest('form');
                const modal = new bootstrap.Modal(document.getElementById('deleteConfirmModal'));
                modal.show();
            });
        });
        document.getElementById('confirmDeleteBtn').addEventListener('click', () => {
            if (deleteForm) deleteForm.submit();
        });
        // Initialize Flatpickr
        flatpickr("#inactive_date", {
            dateFormat: "d/m/Y",
        });
    });
</script>
<script>
    document.addEventListener('DOMContentLoaded', function () {
        const form = document.getElementById('studentFilterForm');

        const filters = [
            'schoolOrgFilter',
            'genderFilter',
            'levelFilter'
        ];

        filters.forEach(id => {
            const el = document.getElementById(id);
            if (el) {
                el.addEventListener('change', () => {
                    form.submit();
                });
            }
        });

        // Optional: search input (submit on enter)
        const searchInput = document.getElementById('studentSearchInput');
        if (searchInput) {
            searchInput.addEventListener('keypress', function (e) {
                if (e.key === 'Enter') {
                    form.submit();
                }
            });
        }
    });
</script>
@endsection