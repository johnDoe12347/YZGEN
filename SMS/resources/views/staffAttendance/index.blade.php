@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                <p class="fw-bold fs-4">@lang('localizationkeys.StaffAttendanceList')</p>
                {{-- Filter Form --}}
                <div class="mb-2 mt-2 bg-white-10 p-4 " style="border-radius: 10px">
                    <form action="{{ route('staffAttendance.index') }}" method="GET" class="mb-3">
                        <div class="row align-items-end">
                            <div class="col-md-3">
                                <label for="position" class="form-label">@lang('localizationkeys.FilterByPosition'):</label>
                                <select class="form-select" name="position">
                                    <option value="">All Positions</option>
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
                                <label for="date" class="form-label">@lang('localizationkeys.FilterbyDate'):</label>
                                <input type="text" placeholder="dd/mm/yyyy" id="attendance_date" autocomplete="off" name="date" class="form-control" value="{{ request('date') }}">
                            </div>
                            <div class="col d-flex justify-content-end mt-2 mt-lg-0">
                                <button class="btn btn-outline-primary me-2 me-lg-4"> @lang('localizationkeys.Search')</button>
                                <a href="{{ route('staffAttendance.create') }}" class="btn btn-outline-primary"> @lang('localizationkeys.TakeAttendance')</a>
                            </div>
                        </div>
                    </form>

                    {{-- Attendance Table --}}
                    <div class="bg-white card border shadow-sm p-3 mt-3">
                    <div class=" card-body table-responsive">
                            <table class="table ">
                            <thead>
                                <tr>
                                    <th>#</th>
                                    <th>@lang('localizationkeys.StaffName')</th>
                                    <th>@lang('localizationkeys.Position')</th>
                                    <th>@lang('localizationkeys.AttendanceDate')</th>
                                    <th>@lang('localizationkeys.Status')</th>
                                    <th>@lang('localizationkeys.Remarks')</th>
                                    <th>@lang('localizationkeys.Actions')</th>
                                </tr>
                            </thead>
                            <tbody>
                                @forelse($attendances as $index => $attendance)
                                    <tr>
                                        <td>{{ $attendances->firstItem() + $index }}</td>
                                        <td>{{ optional($attendance->teacher)->first_name ?? 'Unknown' }}</td>
                                        <td>{{ $attendance->position }}</td>
                                        <td>{{ \Carbon\Carbon::parse($attendance->attendanced_date)->format('Y-m-d') }}</td>
                                        <td>{{ ucfirst($attendance->status) }}</td>
                                        <td>{{ $attendance->remarks }}</td>
                                        <td>
                                            <a href="{{ route('staffAttendance.edit', $attendance->id) }}"
                                                class="btn btn-sm btn-outline-primary">@lang('localizationkeys.Edit')</a>
                                            <form action="{{ route('staffAttendance.destroy', $attendance->id) }}" method="POST"
                                                class="d-inline" onsubmit="return confirm('Are you sure to delete?')">
                                                @csrf
                                                @method('DELETE')
                                                <button
                                                    class="btn btn-sm btn-outline-danger">@lang('localizationkeys.Delete')</button>
                                            </form>
                                        </td>
                                    </tr>
                                @empty
                                    <tr>
                                        <td colspan="7" class="text-center">No records found.</td>
                                    </tr>
                                @endforelse
                            </tbody>
                        </table>
                         </div>
                        {{$attendances->links()}}
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script>
        $(document).ready(function() {
                flatpickr("#attendance_date", {
                enableTime: false,
                dateFormat: "d/m/Y",
            });
        });
    </script>
@endsection