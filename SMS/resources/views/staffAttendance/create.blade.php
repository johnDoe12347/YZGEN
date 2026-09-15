@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                <p class="fw-bold fs-4">@lang('localizationkeys.TakeStaffAttendance')</p>

                {{-- Position Filter Form --}}
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('staffAttendance.create') }}" method="GET" class="mb-3">
                        <div class="row">
                            <div class="col-md-3">
                                <label for="position"
                                    class="form-label fw-bold">@lang('localizationkeys.SelectPosition')<sup><i
                                            class="bi bi-asterisk text-danger"></i></sup></label>
                                <select class="form-select" name="position" required>
                                    <option value="" disabled {{ request('position') ? '' : 'selected' }}>Select Position
                                    </option>
                                    <option value="Founder" {{ request('position') == 'Founder' ? 'selected' : '' }}>Founder
                                    </option>
                                    <option value="ကျောင်းအုပ်ကြီး" {{ request('position') == 'ကျောင်းအုပ်ကြီး' ? 'selected' : '' }}>ကျောင်းအုပ်ကြီး</option>
                                    <option value="မူလတန်းပြ" {{ request('position') == 'မူလတန်းပြ' ? 'selected' : '' }}>
                                        မူလတန်းပြ
                                    </option>
                                    <option value="အလယ်တန်း​ပြ" {{ request('position') == 'အလယ်တန်း​ပြ' ? 'selected' : '' }}>
                                        အလယ်တန်း​ပြ</option>
                                    <option value="အထက်တန်းပြ" {{ request('position') == 'အထက်တန်းပြ' ? 'selected' : '' }}>
                                        အထက်တန်းပြ</option>
                                    <option value="ကွန်ပြူတာဆရာ" {{ request('position') == 'ကွန်ပြူတာဆရာ' ? 'selected' : '' }}>
                                        ကွန်ပြူတာဆရာ</option>
                                    <option value="ကျောင်းဝန်ထမ်း" {{ request('position') == 'ကျောင်းဝန်ထမ်း' ? 'selected' : '' }}>ကျောင်းဝန်ထမ်း</option>
                                </select>
                            </div>

                            <div class="col-md-3">
                                <label for="date" class="form-label">@lang('localizationkeys.SelectAttendanceDate'):</label>
                                 <input  type="text" id="attendance_date" name="date" class="form-control"  autocomplete="off" 
                                    value="{{ request('date', \Carbon\Carbon::now()->format('d/m/Y')) }}" required>
                            </div>
                            <div class="col d-flex justify-content-end align-items-end">
                                <button type="submit" class="btn btn-outline-primary ms-auto">
                                    @lang('localizationkeys.Search')
                                </button>
                                <a href="{{ route('staffAttendance.index') }}" class="btn btn-outline-primary ms-4">
                                    @lang('localizationkeys.Back')
                                </a>
                            </div>
                        </div>
                    </form>

                    {{-- Attendance Table --}}
                    @if(isset($staffs) && count($staffs) > 0)
                        <table class="table table-bordered bg-white" id="attendance-table">
                            <thead>
                                <tr>
                                    <th>#</th>
                                    <th>@lang('localizationkeys.StaffName')</th>
                                    <th>@lang('localizationkeys.Position')</th>
                                    <th>@lang('localizationkeys.AttendanceDate')</th>
                                    <th>@lang('localizationkeys.Status')</th>
                                    <th>@lang('localizationkeys.Remarks')</th>
                                </tr>
                            </thead>
                            <tbody>
                                @foreach($staffs as $index => $staff)
                                    <tr data-staff-id="{{ $staff->id }}">
                                        <td>{{ $index + 1 }}</td>
                                        <td>{{ $staff->first_name }}</td>
                                        <td class="position-value">
                                            <span>{{ $staff->teacher_level }}</span>
                                            <input type="hidden" class="position-hidden" value="{{ $staff->teacher_level }}">
                                        </td>
                                        <td class="attendance-date">
                                            <span>{{ request('date') }}</span>
                                            <input type="hidden" class="attendance-date-value" value="{{ request('date') }}">
                                        </td>
                                        <td>
                                            <select class="form-select status-select">
                                                <option value="present">@lang('localizationkeys.Present')</option>
                                                <option value="absent">@lang('localizationkeys.Absent')</option>
                                                <option value="leave">@lang('localizationkeys.Leave')</option>
                                                <option value="other">@lang('localizationkeys.Other')</option>
                                            </select>
                                        </td>
                                        <td><input type="text" class="form-control remarks-input"></td>
                                    </tr>
                                @endforeach
                            </tbody>
                        </table>

                        <button class="btn btn-outline-primary"
                            onclick="submitStaffAttendance()">@lang('localizationkeys.TakeAttendance')</button>
                    @endif
                </div>
            </div>
        </div>
    </div>

    <script>
        function submitStaffAttendance() {
            if (!confirm('Are you sure to take staff attendance?')) return;

            const rows = document.querySelectorAll('#attendance-table tbody tr');
            const attendances = [];

            rows.forEach(row => {
                const staffId = row.getAttribute('data-staff-id');
                const position = row.querySelector('.position-hidden').value;
                const attendanced_date = row.querySelector('.attendance-date-value').value;
                const status = row.querySelector('.status-select').value;
                const remarks = row.querySelector('.remarks-input').value;

                attendances.push({
                    staff_id: parseInt(staffId),
                    position,
                    attendanced_date,
                    status,
                    remarks
                });
            });

            fetch("{{ route('staffAttendance.store') }}", {
                method: "POST",
                headers: {
                    'Content-Type': 'application/json',
                    'X-CSRF-TOKEN': '{{ csrf_token() }}',
                    'Accept': 'application/json'
                },
                body: JSON.stringify(attendances)
            })
                .then(response => {
                    if (!response.ok) return response.json().then(err => { throw err; });
                    return response.json();
                })
                .then(data => {
                    alert(data.message || 'Staff attendance saved successfully!');
                    window.location.href = "{{ route('staffAttendance.index') }}";
                })
                .catch(error => {
                console.error(error);

                let message = "Something went wrong while submitting attendance.";

                if (error?.errors) {
                    message = Object.values(error.errors).flat().join('\n');
                } 
                else if (error?.error) {
                    message = error.error;
                }
                else if (error?.message) {
                    message = error.message;
                }

                alert(message);
            });
        }
         $(function() {
            flatpickr("#attendance_date", {
                    enableTime: false,
                    dateFormat: "d/m/Y",
                });
    });
    </script>
@endsection